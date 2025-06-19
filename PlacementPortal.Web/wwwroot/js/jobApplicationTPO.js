$(document).ready(function () {
  GetJobApplications();
});

let searchFilterJobApp = $("#searchFilterJobApp").val();
let pageSizeJobApp = 1;
let pageNumberJobApp = 1;
let sortColumnJobApp;
let sortOrderJobApp;
let statusFilterJobApp = -1;

$(document).on("keyup", "#searchFilterJobApp", function (e) {
  e.preventDefault();
  e.stopPropagation();
  searchFilterJobApp = $(this).val();
  pageNumberJobApp = 1;
  GetJobApplications();
});

$(document).on("change", "#pageSizeJobApp", function () {
  pageNumberJobApp = 1;
  pageSizeJobApp = $(this).val();
  GetJobApplications();
});

$(document).on("change", "#jobApplicationStatus", function () {
  statusFilterJobApp = Number($(this).val());
  GetJobApplications();
});

$(document).on("click", "#nextJobApp", function () {
  pageNumberJobApp = pageNumberJobApp + 1;
  GetJobApplications();
});

$(document).on("click", "#previousJobApp", function () {
  pageNumberJobApp = pageNumberJobApp - 1;
  GetJobApplications();
});

$(document).on("click", ".application-view", function () {
  const jobApplicationId = $(this).attr("data-applicationid");
  GetApplicationDetails(jobApplicationId);
});

$(document).on("click", ".sort-order-jobappstudent", function () {
  sortOrderJobApp = $(this).attr("data-sortorder");
  sortColumnJobApp = $(this).attr("data-sortcolumn");
  console.log(`The Sort column is ${sortOrderJobApp}`);
  GetJobApplications();
})

$(document).on("click", "#clearFiltersJobApp", function () {
  searchFilterJobApp = "";
  statusFilterJobApp = "";
  $("#searchFilterJobApp").val("");
  $("#jobApplicationStatus").val("")
  GetJobApplications();
  // GetApplicationDetails(jobApplicationId);
});

function GetJobApplications() {
  $.ajax({
    url: "/JobApplication/ViewApplicationsPaginated",
    type: "GET",
    data: {
      CurrentPage: pageNumberJobApp,
      PageSize: pageSizeJobApp,
      SearchFilter: searchFilterJobApp,
      SortColumn : sortColumnJobApp,
      SortOrder : sortOrderJobApp,
      StatusFilter : statusFilterJobApp
    },
    success: function (response) {
      $("#allApplicationsContainer").html(response);
    },
    error: function (xhr, status, error) {
      console.warn(status);
      console.warn(xhr);
      console.warn(error);
    },
  });
}

function GetApplicationDetails(jobApplicationId) {
  $.ajax({
    url: "/JobApplication/GetJobApplicationDetails",
    type: "GET",
    data: {
      applicationId: jobApplicationId,
    },
    success: function (response) {
      $("#applicationViewContainer").html(response);
    },
    error: function (xhr, status, error) {
      console.warn(status);
      console.warn(xhr);
      console.warn(error);
    },
  });
}
