$(document).ready(function () {
  GetJobApplications();
});

let searchFilterJobApp = $("#searchFilterJobApp").val();
let pageSizeJobApp = 5;
let pageNumberJobApp = 1;

$(document).on("keyup", "#searchFilterJobApp", function (e) {
  e.preventDefault();
  e.stopPropagation();
  searchFilterJobApp = $(this).val();
  pageNumberJobApp = 1;
  GetJobApplications();
});

// Item Size Dropdown
$(document).on("change", "#pageSize", function () {
  pageNumberJobApp = 1;
  pageSizeJobApp = $(this).val();
  GetJobApplications();
});

// Next Page Button in Pagination
$(document).on("click", "#next", function () {
  pageNumberJobApp = pageNumberJobApp + 1;
  GetJobApplications();
});

// Previous Page Button in Pagination
$(document).on("click", "#previous", function () {
  pageNumberJobApp = pageNumberJobApp - 1;
  GetJobApplications();
});

$(document).on("click", ".application-view", function () {
  const jobApplicationId = $(this).attr("data-applicationid");
  GetApplicationDetails(jobApplicationId);
});

function GetJobApplications() {
  $.ajax({
    url: "/JobApplication/ViewApplicationsPaginated",
    type: "GET",
    data: {
      CurrentPage: pageNumberJobApp,
      PageSize: pageSizeJobApp,
      SearchFilter: searchFilterJobApp,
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
