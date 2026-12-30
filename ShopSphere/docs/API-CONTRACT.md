# ShopSphere API Contract

The API runs at `http://localhost:5242` in the Development launch profile. Use a bearer token from `POST /api/auth/login` for protected routes. Amounts are Bangladeshi taka (BDT), represented as decimal JSON numbers.

## Access rules

| Role | Access |
| --- | --- |
| Anonymous | Product/category reads, register, login |
| Customer | Own cart, orders, payments, delivery tracking |
| Staff | Order, delivery, inventory and payment reads; order/delivery updates |
| Admin | Staff and user management, catalog management, stock adjustments, all operations and sales |

## Routes

| Method | Route | Access | Purpose |
| --- | --- | --- | --- |
| `POST` | `/api/auth/register` | Anonymous | Create a customer account and return a token |
| `POST` | `/api/auth/login` | Anonymous | Authenticate and return a token with roles |
| `GET` | `/api/auth/me` | Signed in | Return current account information |
| `GET` | `/api/products` | Anonymous | Search, filter and page through active products |
| `GET` | `/api/products/{id}` | Anonymous | Read one product |
| `POST`, `PUT`, `DELETE` | `/api/products[/{id}]` | Admin | Create, edit or deactivate products |
| `GET` | `/api/categories[/{id}]` | Anonymous | Read active categories |
| `POST`, `PUT`, `DELETE` | `/api/categories[/{id}]` | Admin | Create, edit or deactivate categories |
| `GET`, `POST` | `/api/cart`, `/api/cart/items` | Customer | Read cart and add an item |
| `PUT`, `DELETE` | `/api/cart/items/{productId}` | Customer | Change quantity or remove an item |
| `POST` | `/api/orders` | Customer | Place an order from the submitted shipping details and items |
| `GET` | `/api/orders/mine` | Customer | List the signed-in customer's orders |
| `GET` | `/api/orders/{id}` | Customer, Staff, Admin | Read an order; customer ownership is checked |
| `GET` | `/api/orders` | Staff, Admin | List orders for operations |
| `PUT` | `/api/orders/{id}/status` | Staff, Admin | Update order status |
| `POST` | `/api/payments/orders/{orderId}` | Customer | Run the simulated payment workflow |
| `GET` | `/api/payments/orders/{orderId}` | Customer, Staff, Admin | Read a payment; customer ownership is checked |
| `GET` | `/api/payments` | Staff, Admin | List payment records |
| `PUT` | `/api/payments/{paymentId}/status` | Admin | Update payment status |
| `GET` | `/api/inventory[/{productId}]` | Staff, Admin | Read stock availability |
| `GET` | `/api/inventory/transactions` | Staff, Admin | Read stock history, optionally filtered by product |
| `POST` | `/api/inventory/{productId}/adjustments` | Admin | Adjust stock with a reason |
| `GET` | `/api/deliveries/mine` | Customer | List own delivery records |
| `GET` | `/api/deliveries` | Staff, Admin | List delivery records |
| `PUT` | `/api/deliveries/orders/{orderId}/schedule` | Staff, Admin | Schedule an order delivery |
| `PUT` | `/api/deliveries/{deliveryId}/status` | Staff, Admin | Update delivery status |
| `GET` | `/api/sales`, `/api/sales/summary` | Admin | Read sales and an aggregate summary, optionally date-filtered |
| `GET` | `/api/admin/dashboard` | Admin | Read dashboard metrics |
| `GET` | `/api/users` | Admin | List users and roles |
| `POST` | `/api/users/staff` | Admin | Create a Staff account |
| `PUT` | `/api/users/{id}/active` | Admin | Activate or deactivate an account |

The payment endpoint is a development demo and does not contact a payment processor. Request DTOs and response shapes are defined under `ShopSphereAPI/DTOs/`.
