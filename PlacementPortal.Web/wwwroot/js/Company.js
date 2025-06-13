// Companies List Pagination
let companyIdForJobsFetching;
let searchFilter = $("#searchFilterProfile").val();
let pageSize = 5;
let pageNumber = 1;
let jobFiltersObj = {
    JobDomain: "",
    MaxPackage: -1,
    MinPackage: -1,
    MaxBacklogsAllowed: -1,
    MinCgpaRequired: -1
};

function GetCompaniesListMain() {
    console.log("This is only calling")
    $.ajax({
        url: "/Company/RenderCompanyListMainPage",
        type: "GET",
        success: function (response) {
            $("#TPOMainContainer").html(response);
            GetCompaniesList();
        },
        error: function (xhr, status, error) {
            console.warn(status)
            console.warn(xhr)
            console.warn(error)

        },
    });
}



$(document).on("keyup", "#searchFilterProfile", function (e) {
    e.preventDefault();
    e.stopPropagation();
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

$(document).on('click', '.job-listing-apply-btn', function(){
    const companyId = $(this).attr("data-companyid");
    const companyJobId = $(this).attr("data-joblistingid")
    console.log(`Comapny Id is ${companyId} and Job listing Id is ${companyJobId}`);
    ApplyForJob(companyJobId)
})

function ApplyForJob(jobListingId){
    $.ajax({
        url: "/JobApplication/ApplyForJob",
        type: "POST",
        data: {
            jobListingId : jobListingId,
        },
        success: function (response) {
            response.success ? toastr.success(response.message) : toastr.error(response.message);
        },
        error: function (xhr, status, error) {
            alert("An error occurred: " + error);
            console.warn(error);
        },
    });
}

function GetCompaniesList() {
    $.ajax({
        url: "/Company/GetCompaniesList",
        type: "POST",
        data: {
            pageSize: pageSize,
            currentPage: pageNumber,
            searchKeyword: searchFilter,
            jobSearchFilters: jobFiltersObj
        },
        success: function (response) {
            $("#companiesFilteredListContainer").html(response);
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
    GetCompaniesListMain();
})

$(document).on('click', '#companyJobsListing', function () {
    console.log('Job profile modal should be opened');
    const companyId = $(this).attr("data-companyid");
    companyIdForJobsFetching = companyId;
    console.log(`Job modal opened for company id ${companyId}`)
    RenderJobsByCompany();
})

$(document).on('click', '#clearJobFilters', function () {
    jobFiltersObj = {
        JobDomain: "",
        MaxPackage: -1,
        MinPackage: -1,
        MaxBacklogsAllowed: -1,
        MinCgpaRequired: -1
    };
    clearJobFilters();
    GetCompaniesList();
    console.log("This button is getting clicked")
});

$(document).on('click', '#submitJobFilters', function (e) {
    e.preventDefault();
    console.log('The submit button was clicked');
    const minPackageFilter = parseFloat($('input[name="MinPackage"]').val());
    const maxPackageFilter = parseFloat($('input[name="MaxPackage"]').val());
    const searchFilter = ($('input[name="SearchTermJob"]')).val();
    const jobDomainFilter = ($('select[name="JobDomainFilter"]')).val();
    const minCGPAFilter = parseFloat($('input[name="MinCGPAFilter"]').val());
    const maxBacklogsFilter = parseInt($('input[name="MaxBacklogsFilter"]').val());

    jobFiltersObj = {
        JobDomain: jobDomainFilter,
        MaxBacklogsAllowed: maxBacklogsFilter,
        MaxPackage: maxPackageFilter,
        MinCgpaRequired: minCGPAFilter,
        MinPackage: minPackageFilter
    };

    console.log('Job Filters are as follows');
    console.log(jobFiltersObj)

    console.log(minPackageFilter, maxPackageFilter)

    if (minPackageFilter && maxPackageFilter && minPackageFilter > maxPackageFilter) {
        toastr.error("Min package cannot be greater than Max Package");
        return;
    }

    console.log('Submit happened after all the validations')
    GetCompaniesList();
})

function clearJobFilters() {
    $('#filterForm')[0].reset();
    $('#resultInfo').hide();
}

function RenderJobsByCompany() {
    console.log("When viewing jobs in modals");
    console.log(jobFiltersObj)
    $.ajax({
        url: "/Company/GetJobListingsByCompany",
        type: "Post",
        data: {
            companyId: companyIdForJobsFetching,
            pageSize: pageSizeJobListing,
            currentPage: pageNumberJobListing,
            searchKeyword: searchFilterJobListing,
            jobSearchFilters : jobFiltersObj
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
