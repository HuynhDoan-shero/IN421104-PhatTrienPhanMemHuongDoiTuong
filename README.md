
US-01 · Khách hàng: Đặt mua bó hoa trực tuyến

    Còn hàng trong kho (Stock >= Quantity) ➜ Đặt mua ➜ Tạo Đơn hàng (Pending), tạm giữ tồn kho

    Hết hàng trong kho (Stock = 0) ➜ Đặt mua ➜ Bị từ chối (thông báo hết hàng, không tạo đơn)

US-02 · Khách hàng: Hủy đơn hàng đã đặt

    Đơn chưa xử lý (Status = Pending) ➜ Xác nhận hủy ➜ Chuyển trạng thái sang Cancelled, hoàn trả số lượng hoa về kho

    Đơn đang cắm/đang giao (Status != Pending) ➜ Xác nhận hủy ➜ Bị từ chối (báo lỗi không thể hủy trực tuyến)

US-03 · Nhân viên: Cập nhật chuẩn bị và xuất giao hoa

    Đơn hợp lệ (Pending) ➜ Bấm hoàn tất cắm hoa ➜ Chuyển trạng thái sang ReadyForDelivery, ghi nhận mốc thời gian hoàn thành

    Đơn đã bị hủy (Cancelled) ➜ Cố gắng thao tác tiếp nhận ➜ Ném lỗi InvalidOperationException (từ chối xử lý đơn đã hủy)

US-04 · Quản lý: Nhập thêm số lượng hoa vào kho

    Dữ liệu hợp lệ (Quantity > 0, ImportPrice > 0) ➜ Lưu phiếu nhập ➜ Cộng dồn tồn kho Stock, chuyển trạng thái InStock

    Dữ liệu không hợp lệ (Quantity <= 0) ➜ Lưu phiếu nhập ➜ Ném lỗi kiểm tra dữ liệu (Validation Error), không tăng tồn kho

US-05 · Quản lý: Ngừng kinh doanh mẫu hoa lỗi mốt / hư hỏng

    Mẫu hoa đang bán (Status = Active) ➜ Thực hiện vô hiệu hóa ➜ Gọi Deactivate(), chuyển sang Inactive, ẩn khỏi danh mục mua sắm

    Mẫu hoa đang ẩn và hết hàng (Inactive & Stock = 0) ➜ Cố gắng kích hoạt lại (Activate) ➜ Bị từ chối (yêu cầu nhập kho trước khi mở bán lại)

```mermaid
classDiagram
    class Customer {
        +Guid Id
        +string FullName
        +string Phone
        +string Address
        +CustomerStatus Status
        +DateTime CreatedAt
        +Create(fullName, phone, address) Customer
        +Deactivate() void
    }

    class FlowerProduct {
        +Guid Id
        +string Name
        +decimal Price
        +int Stock
        +ProductStatus Status
        +Create(name, price, stock) FlowerProduct
        +AddStock(quantity) void
        +ReduceStock(quantity) void
        +Deactivate() void
    }

    class Order {
        +Guid Id
        +Guid CustomerId
        +DateTime OrderDate
        +OrderStatus Status
        +decimal TotalAmount
        +IReadOnlyList~OrderDetail~ Details
        +Create(customerId) Order
        +AddDetail(product, quantity) void
        +ConfirmReady() void
        +Cancel() void
    }

    class OrderDetail {
        +Guid Id
        +Guid OrderId
        +Guid ProductId
        +int Quantity
        +decimal UnitPrice
        +Create(orderId, productId, quantity, unitPrice) OrderDetail
        +CalculateSubTotal() decimal
    }

    class DeliveryReceipt {
        +Guid Id
        +Guid OrderId
        +string ShipperName
        +DateTime DispatchedAt
        +DeliveryStatus Status
        +Create(order, shipperName) DeliveryReceipt
        +CompleteDelivery() void
    }

    Customer "1" --> "*" Order : dat mua
    Order "1" *-- "1..*" OrderDetail : gom
    FlowerProduct "1" <-- "*" OrderDetail : tham chieu
    Order "1" --> "0..1" DeliveryReceipt : xuat giao
```