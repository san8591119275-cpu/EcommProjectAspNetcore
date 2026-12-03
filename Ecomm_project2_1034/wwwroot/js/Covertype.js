var datatable;
$(document).ready(function () {
    loaddatatable()
});
function loaddatatable() {
    datatable = $("#tblData").DataTable({
        "ajax": {
            "url": "/Admin/Covertype/GetAll",

        },
        "columns": [
            { "data":"name" , "width": "70%" },
            {
                "data":"id",
                "render": function (data) {
                    return `
                    <div class="text-center">
<a href="/Admin/Covertype/Upsert/${data}" class="btn btn-info"><i class="fas fa-edit"></i></a>
<a class="btn btn-danger" onclick=Delete("/Admin/Covertype/Delete/${data}")><i class="fas fa-trash-alt"></i></a>


</div>



`;
                }
            }
            ]

        })
}
function Delete(url) {
    //alert(ur)
    swal({
        title: "want to delete data",
        text: "Deleted infomation",
        icon: "warning",
        dangerModel: true,
        buttons: true
    }).then((willDelete) => {
        if (willDelete) {
            $.ajax({
                url: url,
                type: "DELETE",
                success: function (data) {
                    if (data.success) {
                        toastr.success(data.message);
                        datatable.ajax.reload();
                    }
                    else {
                        toastr.success(data.message);
                    }
                }
            })
        }
    })

}





