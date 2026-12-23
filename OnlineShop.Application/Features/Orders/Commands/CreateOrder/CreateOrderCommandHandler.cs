using MediatR;
using OnlineShop.Domain.Entities;
using OnlineShop.Domain.IRepository;

namespace OnlineShop.Application.Features.Orders.Commands.CreateOrder
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICartItemRepository _cartItemRepository;
        private readonly IGenericRepository<Order> _orderRepository;
        private readonly IGenericRepository<OrderItem> _orderItemRepository;
        private readonly IGenericRepository<Product> _productRepository;
        private readonly IGenericRepository<Cart> _cartRepository;

        public CreateOrderCommandHandler(
            IUnitOfWork unitOfWork,
            IGenericRepository<Cart> cartRepository,
            ICartItemRepository cartItemRepository,
            IGenericRepository<Order> orderRepository,
            IGenericRepository<OrderItem> orderItemRepository,
            IGenericRepository<Product> productRepository)
        {
            _cartRepository = cartRepository;
            _unitOfWork = unitOfWork;
            _cartItemRepository = cartItemRepository;
            _orderItemRepository = orderItemRepository;
            _orderRepository = orderRepository;
            _productRepository = productRepository;
        }

        public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            // CHECKIN IF THERE IS CART .
            Cart? cart = await _cartRepository.GetByIdAsync(request.CartId, cancellationToken);
            if (cart == null)
            {
                throw new KeyNotFoundException($"Cart with Id {request.CartId} not found.");
            }

            // GETTING CARTITEMS AND SEE IF THEY ARE EMPTY .
            var cartItems = await _cartItemRepository.GetByCartIdAsync(request.CartId, cancellationToken);
            if (!cartItems.Any())
            {
                throw new InvalidOperationException("Cannot create an order from an empty cart.");
            }

            // ۳. فاز اعتبارسنجی: بررسی وجود کالا و بررسی موجودی انبار برای همه آیتم‌ها
            var productsDict = new Dictionary<Guid, Product>();

            foreach (var cartItem in cartItems)
            {
                // CHECKING EACH PRODUCT IN CARTITEMS .
                Product? product = await _productRepository.GetByIdAsync(cartItem.ProductId, cancellationToken);
                if (product == null)
                {
                    throw new KeyNotFoundException($"Product with Id {cartItem.ProductId} not found.");
                }

                // LOGIC : STOCK < QUANTITY
                if (product.Stock < cartItem.Quantity)
                {
                    throw new InvalidOperationException($"Insufficient stock for product '{product.Name}'. Available: {product.Stock}, Requested: {cartItem.Quantity}");
                }

                // نگه‌داشتن محصول برای استفاده در فاز بعدی (تا دوباره کوئری نزنیم)
                productsDict[cartItem.ProductId] = product;
            }

            // ۴. Create Order
            Order order = new Order
            {
                TotalAmount = 0
            };

            foreach (var cartItem in cartItems)
            {
                var product = productsDict[cartItem.ProductId];

                // make orderitem
                OrderItem orderItem = new OrderItem
                {
                    Quantity = cartItem.Quantity,
                    UnitPrice = product.Price,
                    OrderId = order.Id,
                    ProductId = cartItem.ProductId
                };

                order.TotalAmount += (orderItem.UnitPrice * orderItem.Quantity);

                // LOGIC : AFTER IT HAPPENT => STOCK - QUANTITY
                product.Stock -= cartItem.Quantity;

                await _orderItemRepository.AddAsync(orderItem, cancellationToken);
                _cartItemRepository.Remove(cartItem);
            }

            await _orderRepository.AddAsync(order, cancellationToken);

           
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return order.Id;
        }
    }
}
