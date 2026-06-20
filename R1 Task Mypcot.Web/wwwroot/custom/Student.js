$(document).ready(function () {
    lodeTable();
    $("#btnupdate").hide();
    $("#btnSave").click(function () {
        Save();
    })

    $("#btnupdate").click(function () {
        alert("come");
        Update()
    })
    
})



function Save() {

    var formData = new FormData();

    formData.append("Name", $("#Name").val());
    formData.append("Email", $("#Email").val());
    formData.append("Phone", $("#Phone").val());
    formData.append("Age", $("#Age").val());
    formData.append("Gender", $("input[name='Gender']:checked").val());
    formData.append("Address", $("#Address").val());

    var image = $("#Image")[0].files[0];

    if (image != null) {
        formData.append("ImageFile", image);
    }

    $.ajax({
        url: "/Student/Save",
        type: "POST",
        data: formData,
        processData: false,
        contentType: false,
        success: function (response) {

            if (response.success) {
                alert("Record Saved Successfully");
                lodeTable()
            }
            else {
                alert("Record Not Saved");
            }
        }
    });
}



function lodeTable() {

    $.ajax({
        url: '/Student/LodeData',
        type: 'GET',
        dataType: 'json',
        success: function (response) {
           
            $("#tblstudent tbody").empty();
            var data = "";
            $.each(response, function (index, item) {

                data += "<tr>";
                data += "<td>" + item.name + "</td>";
                data += "<td>" + item.email + "</td>";
                data += "<td>" + item.phone + "</td>";
                data += "<td>" + item.address + "</td>";
                data += "<td>" + item.age + "</td>";
                data += "<td>" + item.gender + "</td>";
                data += "<td><img src='" + item.image + "' width='80' height='80'/></td>";
                data += "<td>" + item.createdByUser + "</td>";

                data += "<td>";
                data += "<button class='btn btn-sm btn-primary me-1' onclick='GetId(" + item.id + ")'>Edit</button>";
                data += "<button class='btn btn-sm btn-danger' onclick='Delete(" + item.id + ")'>Delete</button>";
                data += "</td>";


                data += "</tr>";

            });
            $("#tblstudent tbody").append(data);
        }

    })
}

function Delete(id) {
    alert("Can You Shour Delete This Record ****");

    $.ajax({
        url: '/Student/Delete/'+id,
        type: 'DELETE',
        dataType: 'json',
        success: function (responce) {
            if (responce != null) {
                alert("Delete Successfully");
                lodeTable()
            }
            else
            {
                alert("Record Not Delete");
            }

            
        }
    })
}

function GetId(id) {
    /*alert(id);*/
    $.ajax({
        url: '/Student/GetById/' + id,
        type: 'GET',
        dataType: 'json',
        success: function (response) {
            $("#Id").val(response.id);
            $("#Name").val(response.name);
            $("#Email").val(response.email);
            $("#Phone").val(response.phone);
            $("#Age").val(response.age);
            $("#Address").val(response.address);

            $("input[name='Gender'][value='" + response.gender + "']").prop("checked", true);

            $("#btnSave").hide();
            $("#btnupdate").show();
        }
    })
}

function Update() {
    var formData = new FormData();
    formData.append("Id", $("#Id").val());
    formData.append("Name", $("#Name").val());
    formData.append("Email", $("#Email").val());
    formData.append("Phone", $("#Phone").val());
    formData.append("Age", $("#Age").val());
    formData.append("Gender", $("input[name='Gender']:checked").val());
    formData.append("Address", $("#Address").val());

    var image = $("#Image")[0].files[0];

    if (image != null) {
        formData.append("ImageFile", image);
    }

    $.ajax({
        url: "/Student/Update",
        type: "PUT",
        data: formData,
        processData: false,
        contentType: false,
        success: function (response) {

            if (response.success) {
                alert("Record Upate Successfully");
                lodeTable()
            }
            else {
                alert("Record Not Update");
            }
        },
        error: function (xhr) {
            console.log(xhr);
            alert("Error occurred");
        }
    });
}