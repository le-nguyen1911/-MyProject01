$(function () {
    console.log("✅ Products page JS loaded");

    var _productService = abp.services.app.product;
    var _$table = $('#ProductsTable tbody');
    var _$form = $('#ProductForm');
    var editId = null;

    // 🟢 Load danh sách sản phẩm
    function loadProducts() {
        _productService.getAll().done(function (result) {
            _$table.empty();

            if (!result || !result.items || result.items.length === 0) {
                _$table.append('<tr><td colspan="6" class="text-center text-muted">No products found</td></tr>');
                return;
            }

            result.items.forEach((p, i) => {
                _$table.append(`
                    <tr>
                        <td>${i + 1}</td>
                        <td>${p.name}</td>
                        <td>${p.description ?? ''}</td>
                        <td>${p.price}</td>
                        <td>${p.stockQuantity}</td>
                        <td>
                            <button class="btn btn-info btn-sm edit-product" data-id="${p.id}">
                                <i class="fa fa-edit"></i>
                            </button>
                            <button class="btn btn-danger btn-sm delete-product" data-id="${p.id}">
                                <i class="fa fa-trash"></i>
                            </button>
                        </td>
                    </tr>
                `);
            });
        });
    }

    // 🟢 Thêm hoặc cập nhật sản phẩm
    $('#SaveProductBtn').click(function () {
        var product = {
            id: editId,
            name: $('#Name').val(),
            description: $('#Description').val(),
            price: parseFloat($('#Price').val()),
            stockQuantity: parseInt($('#StockQuantity').val())
        };

        if (!product.name || isNaN(product.price)) {
            abp.notify.warn("Please fill all required fields!");
            return;
        }

        abp.ui.setBusy(_$form);

        var action = editId
            ? _productService.update(product)
            : _productService.create(product);

        action.done(function () {
            abp.notify.success(editId ? 'Product updated successfully!' : 'Product added successfully!');
            editId = null;
            _$form[0].reset();
            loadProducts();
        }).always(function () {
            abp.ui.clearBusy(_$form);
        });
    });

    // 🟢 Sửa sản phẩm
    _$table.on('click', '.edit-product', function () {
        var id = $(this).data('id');
        _productService.get({ id: id }).done(function (res) {
            editId = res.id;
            $('#Name').val(res.name);
            $('#Description').val(res.description);
            $('#Price').val(res.price);
            $('#StockQuantity').val(res.stockQuantity);
            abp.notify.info('Editing product: ' + res.name);
        });
    });

    // 🟢 Xóa sản phẩm
    _$table.on('click', '.delete-product', function () {
        var id = $(this).data('id');
        abp.message.confirm('Are you sure you want to delete this product?', 'Confirm', function (isConfirmed) {
            if (isConfirmed) {
                _productService.delete({ id: id }).done(function () {
                    abp.notify.success('Deleted successfully');
                    loadProducts();
                });
            }
        });
    });

    // 🟢 Xóa form
    $('#ClearFormBtn').click(function () {
        _$form[0].reset();
        editId = null;
        abp.notify.info('Form cleared');
    });

    // 🟢 Khi load trang xong → tải danh sách
    loadProducts();
});
