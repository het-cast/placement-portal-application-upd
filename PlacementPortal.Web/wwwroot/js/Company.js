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
    MinCgpaRequired: -1,
    StudentCGPA : -1,
    StudentBacklog : -1
};

function GetStudentDetails() {
    return new Promise((resolve, reject) => {
        $.ajax({
            url: "/Student/GetCompleteStudentDetailsJson",
            type: "Get",
            success: function (data) {
                resolve(data);
            },
            error: function (xhr, status, error) {
                reject(0);
            },
        });
    });
}

async function RetrieveStudentDetails() {
    const jsonData = await GetStudentDetails();
    return jsonData.data;
}

function GetCompaniesListMain() {
    $.ajax({
        url: "/Company/RenderCompanyListMainPage",
        type: "GET",
        success: function (response) {
            if (response.success == false) {
                toastr.error(response.message);
            }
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

$(document).on("click", "#viewEligibleCompanies", async function (e) {
    e.preventDefault();
    clearJobFilters();
    ResetJobListingVariables();
    searchFilter = "";
    $("#searchFilterProfile").val("");
    const studentData = await RetrieveStudentDetails();
    console.log(studentData)
    console.log(studentData.studentAcademicDetails.cgpa);
    console.log(studentData.studentAcademicDetails.pendingBacklog);
    jobFiltersObj = {
        StudentBacklog: studentData.studentAcademicDetails.pendingBacklog,
        StudentCGPA: studentData.studentAcademicDetails.cgpa,
    };
    GetCompaniesList();
})



$(document).on("keyup", "#searchFilterProfile", function (e) {
    e.preventDefault();
    e.stopPropagation();
    searchFilter = $(this).val();
    pageNumber = 1;
    GetCompaniesList();
});

$(document).on("change", "#pageSize", function () {
    pageNumber = 1;
    pageSize = $(this).val();
    GetCompaniesList();
});

$(document).on("click", "#next", function () {
    pageNumber = pageNumber + 1;
    GetCompaniesList();
});

$(document).on("click", "#previous", function () {
    pageNumber = pageNumber - 1;
    GetCompaniesList();
});

let searchFilterJobListing = $("#searchFunctionalityJobListing").val();
let pageSizeJobListing = 5;
let pageNumberJobListing = 1;

function ResetJobListingVariables() {
    pageNumberJobListing = 1;
    pageSizeJobListing = 5;
    searchFilterJobListing = "";
    searchFilter = "";
}

$(document).on("keyup", "#searchFunctionalityJobListing", function () {
    searchFilter = $(this).val();
    pageNumberJobListing = 1;
    RenderJobsByCompany();
});

$(document).on("change", "#pageSizeJobListing", function () {
    pageNumberJobListing = 1;
    pageSizeJobListing = $(this).val();
    RenderJobsByCompany();
});

$(document).on("click", "#nextJobListing", function () {
    pageNumberJobListing = pageNumberJobListing + 1;
    RenderJobsByCompany();
});

$(document).on("click", "#previousJobListing", function () {
    pageNumberJobListing = pageNumberJobListing - 1;
    RenderJobsByCompany();
});

$(document).on('click', '.job-listing-apply-btn', function () {
    const companyId = $(this).attr("data-companyid");
    const companyJobId = $(this).attr("data-joblistingid")
    ApplyForJob(companyJobId)
})

function ApplyForJob(jobListingId) {
    $.ajax({
        url: "/JobApplication/ApplyForJob",
        type: "POST",
        data: {
            jobListingId: jobListingId,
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
        type: "Post",
        data: {
            pageSize: pageSize,
            currentPage: pageNumber,
            searchKeyword: searchFilter,
            jobSearchFilters: jobFiltersObj
        },
        success: function (response) {
            if (response.success == false) {
                toastr.error(response.message);
            }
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
    GetCompaniesList();
}

$(document).on('click', "#companyListingsNavigation", function () {
    localStorage.removeItem("PartialViewFunctionName");
    localStorage.removeItem("PartialViewFunctionParams");
    GetCompaniesListMain();
})

$(document).on('click', '#companyJobsListing', function () {
    const companyId = $(this).attr("data-companyid");
    companyIdForJobsFetching = companyId;
    console.log(`Company Id is ${companyId}`)
    ResetJobListingVariables();
    RenderJobsByCompany();
})

$(document).on('click', '#clearJobFilters', function () {
    jobFiltersObj = {
        JobDomain: "",
        MaxPackage: -1,
        MinPackage: -1,
        MaxBacklogsAllowed: -1,
        MinCgpaRequired: -1,
        StudentCGPA : -1,
        StudentBacklog : -1
    };
    searchFilter = "";
    $("#searchFilterProfile").val("")
    clearJobFilters();
    GetCompaniesList();
});

$(document).on('click', '#submitJobFilters', function (e) {
    e.preventDefault();
    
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
        MinPackage: minPackageFilter,
        StudentBacklog : -1,
        StudentCGPA : -1
    };

    if (minPackageFilter && maxPackageFilter && minPackageFilter > maxPackageFilter) {
        toastr.error("Min package cannot be greater than Max Package");
        return;
    }

    GetCompaniesList();
})

function clearJobFilters() {
    $('#filterForm')[0].reset();
    $('#resultInfo').hide();
}

function RenderJobsByCompany() {
    $.ajax({
        url: "/Company/GetJobListingsByCompany",
        type: "Post",
        data: {
            companyId: companyIdForJobsFetching,
            pageSize: pageSizeJobListing,
            currentPage: pageNumberJobListing,
            searchKeyword: searchFilterJobListing,
            jobSearchFilters: jobFiltersObj
        },
        success: function (response) {
            if (response.success == false) {
                toastr.error(response.message);
            }
            $("#jobModalBody").html(response);
        },
        error: function (xhr, status, error) {
            console.warn(status)
            console.warn(xhr)
            console.warn(error)
        },
    });
}
