console.log(`Hello Hello Company thing is working`);

$(document).ready(function () {
    GetCompaniesList();
})

function GetCompaniesList() {
    $.ajax({
        url: "/Company/GetCompaniesList",
        type: "POST",
        success: function (response) {
            toastr.success("Woohoo Pagination Working.")
            console.log(`Paginated Companies are as follows`);
            console.log(response);
            $("#companyListsContainer").html(response);
            // if (response.success) {
            //     toastr.success(response.message);
            // } else {
            //     toastr.error(response.message);
            // }
        },
        error: function (xhr, status, error) {
            alert("An error occurred: " + error);
        },
    });
}


function GetCompaniesList() {
    $.ajax({
        url: "/Company/GetCompaniesList",
        type: "POST",
        success: function (response) {
            toastr.success("Woohoo Pagination Working.")
            console.log(`Paginated Companies are as follows`);
            $("#companyListsContainer").html(response);
            toastr.success("Successfully Invoked");
            // if (response.success) {
            //     toastr.success(response.message);
            // } else {
            //     toastr.error(response.message);
            // }
        },
        error: function (xhr, status, error) {
            alert("An error occurred: " + error);
        },
    });
}

$(document).on('click', "#companyListingsNavigation", function () {
    localStorage.removeItem("PartialViewFunctionName");
    localStorage.removeItem("PartialViewFunctionParams");
    console.log("That thing is removed in localstorage and now invoking")
    GetCompaniesList();
})

$(document).on('click', '.jobs-button', function () {
    console.log('Job profile modal should be opened');
    RenderJobsByCompany(1);
})

function RenderJobsByCompany(companyId) {
    $.ajax({
        url: "/Company/GetJobListingsByCompany",
        type: "GET",
        data : companyId,
        success: function (response) {
            // toastr.success("Woohoo Pagination Working.")
            console.log(`Paginated Companies are as follows`);
            toastr.error("Job listings fetched");
            // console.log(response.jobListings)
            $("#jobModalBody").html(response);
            // toastr.success("Successfully Invoked");
            // if (response.success) {
            //     toastr.success(response.message);
            // } else {
            //     toastr.error(response.message);
            // }
        },
        error: function (xhr, status, error) {
            console.warn(status)
            console.warn(xhr)
            console.warn(error)
            // alert("An error occurred: " + error);
        },
    });
}
