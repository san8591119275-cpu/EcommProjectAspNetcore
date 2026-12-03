var datatable;
$(document).ready(function () {
    loaddatatable()
})
function loaddatatable() { 
datatable = $('#tblData').DataTable({
    "ajax": {
        "url": "/Admin/User/GetAll"
    },

    "columns": [
        { "data": "name", "width": "15%" },
        { "data": "email", "width": "15%" },
        { "data": "phoneNumber", "width": "15%" },
        { "data": "company.name", "width": "15%" },
        { "data": "role", "width": "15%" },
        {
            "data": {
                id:"id",lockoutEnd:"lockoutEnd"
            },
            "render": function (data) {
                var today = new Date().getTime();
                var lockout = new Date(data.lockoutEnd).getTime();
                if (lockout > today) {
                    //user lock
                    return `
<div class="text-center">
<a class="btn btn-danger" onclick=LockUnlock('${data.id}')> <i class="fas fa-unlock"></i> &nbsp; Unlock</a>

</div>
`;
                }              
else//user unlock

                {
                    return`
<div class="text-center">
<a class="btn btn-info" onclick=LockUnlock('${data.id}')> <i class="fas fa-lock"></i> &nbsp; Lock</a>

</div>

`;
                }
            }
        }
       
    ]
  
    
})
}
function LockUnlock(id) {
      //alert("Want to Lock user");
    $.ajax({
        url: "/Admin/User/LockuUnlock",
        type: "POST",
        data: JSON.stringify(id),
        contentType: "application/json",
        success: function (data) {
            if (data.success) {
                toastr.success(data.message);
                datatable.ajax.reload();

            }
            else {
                toastr.error(data.message);
            }
        }

    })


}
    