// Companies List Pagination
let companyIdForJobsFetching;
let searchFilter = $("#searchFunctionality").val();
let pageSize = 5;
let pageNumber = 1;

$(document).on("keyup", "#searchFunctionality", function () {
    searchFilter = $(this).val();
    pageNumber = 1;
    GetCompaniesList();
});

// Item Size Dropdown
$(document).on("change", "#pageSize", function () {
    pageNumber = 1;
    pageSize = $(this).val();
    GetCompaniesList();
});

// Next Page Button in Pagination
$(document).on("click", "#next", function () {
    pageNumber = pageNumber + 1;
    GetCompaniesList();
});

// Previous Page Button in Pagination
$(document).on("click", "#previous", function () {
    pageNumber = pageNumber - 1;
    GetCompaniesList();
});


// Comapany Job Listing Navigation
let searchFilterJobListing = $("#searchFunctionalityJobListing").val();
let pageSizeJobListing = 5;
let pageNumberJobListing = 1;


$(document).on("keyup", "#searchFunctionalityJobListing", function () {
    searchFilter = $(this).val();
    pageNumberJobListing = 1;
    RenderJobsByCompany();
});

// Item Size Dropdown
$(document).on("change", "#pageSizeJobListing", function () {
    pageNumberJobListing = 1;
    pageSizeJobListing = $(this).val();
    RenderJobsByCompany();
});

// Next Page Button in Pagination
$(document).on("click", "#nextJobListing", function () {
    pageNumberJobListing = pageNumberJobListing + 1;
    RenderJobsByCompany();
});

// Previous Page Button in Pagination
$(document).on("click", "#previousJobListing", function () {
    pageNumberJobListing = pageNumberJobListing - 1;
    RenderJobsByCompany();
});

function GetCompaniesList() {
    $.ajax({
        url: "/Company/GetCompaniesList",
        type: "POST",
        data: {
            pageSize: pageSize,
            currentPage: pageNumber,
            searchKeyword: searchFilter,
        },
        success: function (response) {
            $("#TPOMainContainer").html(response);
        },
        error: function (xhr, status, error) {
            alert("An error occurred: " + error);
            console.warn(error);
        },
    });
}

function ResetStorageandRenderInitialView() {
    localStorage.removeItem("PartialViewFunctionName");
    localStorage.removeItem("PartialViewFunctionParams");
    debugger;
    console.log("Local Storage Items Remvoed")
    GetCompaniesList();
}

$(document).on('click', "#companyListingsNavigation", function () {
    localStorage.removeItem("PartialViewFunctionName");
    localStorage.removeItem("PartialViewFunctionParams");
    console.log("That thing is removed in localstorage and now invoking")
    GetCompaniesList();
})

$(document).on('click', '#companyJobsListing', function () {
    console.log('Job profile modal should be opened');
    const companyId = $(this).attr("data-companyid"); 
    companyIdForJobsFetching = companyId;
    RenderJobsByCompany();
})

function RenderJobsByCompany() {
    $.ajax({
        url: "/Company/GetJobListingsByCompany",
        type: "GET",
        data: {
            companyId : companyIdForJobsFetching,
            pageSize: pageSizeJobListing,
            currentPage: pageNumberJobListing,
            searchKeyword: searchFilterJobListing,
        },
        success: function (response) {
            console.log(`Paginated Companies are as follows`);
            $("#jobModalBody").html(response);
        },
        error: function (xhr, status, error) {
            console.warn(status)
            console.warn(xhr)
            console.warn(error)

        },
    });
}
