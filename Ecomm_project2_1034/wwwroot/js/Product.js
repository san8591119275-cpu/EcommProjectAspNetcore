var datatable;
$(document).ready(function () {
    loaddatatable();
});

function loaddatatable() {
    datatable = $('#tblData').DataTable({
        "ajax": {
            "url": "/Admin/Product/GetAll"
        },
        "columns": [
            { "data": "title", "width": "15%" },
            { "data": "description", "width": "15%" },
            { "data": "author", "width": "15%" },
            { "data": "isbn", "width": "15%" },
            { "data": "price", "width": "10%" },
            {
                "data": "id",
                "render": function (data) {
                    return `
                        <div class="text-center">
                            <a href='/admin/Product/Upsert/${data}' class="btn btn-info"><i class="fas fa-edit"></i></a>
                            <a class="btn btn-danger" onclick=Delete('/Admin/Product/Delete/${data}')><i class="fas fa-trash-alt"></i></a>
                            <a class="btn btn-success" onclick=Discontinue('/Admin/Product/Discontinue/${data}')><i class="fa-solid fa-ban"></i>Out Of Stock</a>
                            <a class="btn btn-success" onclick=Continue('/Admin/Product/Continue/${data}')><i class="fa-solid fa-check"></i>In Stock</a>

                        </div>`;
                }
            }
        ]
    });
}

function Delete(url) {
    swal({
        title: "Are you sure you want to delete this product?",
        text: "Once deleted, you will not be able to recover this product!",
        icon: "warning",
        buttons: true,
        dangerMode: true
    }).then((willDelete) => {
        if (willDelete) {
            $.ajax({
                url: url,
                type: "DELETE",
                success: function (data) {
                    if (data.success) {
                        toastr.success(data.message);
                        datatable.ajax.reload();
                    } else {
                        toastr.error(data.message);
                    }
                }
            });
        }
    });
}

function Discontinue(url) {
    swal({
        title: "Are you sure you want to discontinue this product?",
        text: "Users will be notified that this product is no longer available.",
        icon: "warning",
        buttons: true,
        dangerMode: true
    }).then((willDiscontinue) => {
        if (willDiscontinue) {
            $.ajax({
                url: url,
                type: "POST",
                success: function (data) {
                    if (data.success) {
                        toastr.success(data.message);
                        datatable.ajax.reload();
                    } else {
                        toastr.error(data.message);
                    }
                }
            });
        }
    });
}

function Continue(url) {
    swal({
        title: "Are you sure you want to Continue this product?",
        text: "Users will be notified that this product is now available.",
        icon: "success",
        buttons: true,
        dangerMode: false,
    }).then((willContinue) => {
        if (willContinue) {
            $.ajax({
                url: url,
                type: "POST",
                success: function (data) {
                    if (data.success) {
                        toastr.success(data.message);
                        datatable.ajax.reload();
                    } else {
                        toastr.error(data.message);
                    }
                }
            });
        }
    });
}