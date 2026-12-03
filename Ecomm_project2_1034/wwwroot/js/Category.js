var abc;
$(document).ready(function(){
    xyz()
})
function xyz() {
    abc = $('#tblData').DataTable({
        "ajax": {
            "url":"/Admin/Category/GetAll"
        },
        "columns": [
            { "data": "name", "width": "70%" },
            { 
                "data": "id",
                "render": function (data) {
                    return `
                <div class="text-center">
<a href='/admin/Category/Upsert/${data}'class="btn btn-info"><i class="fas fa-edit"></i></a>
<a class="btn btn-danger" onclick=Delete('/Admin/Category/Delete/${data}')><i class="fas fa-trash-alt"></i></a>

</div >


`;
                }
                }
            ]
    })
}

function Delete(url) {
    //alert(url)
    swal({
        title: "want to delete data",
        text: "Deleted infomation",
        icon: "warning",
        dangerModel:true,
        buttons: true
    }).then((willDelete) => {
        if (willDelete) {
            $.ajax({
                url: url,
                type: "DELETE",
                success: function(data) {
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