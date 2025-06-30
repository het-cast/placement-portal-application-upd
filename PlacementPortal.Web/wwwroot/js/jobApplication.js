$(document).ready(function () {
  GetJobApplicationsByStudent();
});
let searchFilterJobApplication = $("#searchFilterJobApplication").val();
let pageSizeJobApplication = 5;
let pageNumberJobApplication = 1;
let sortOrderJobApplication;
let sortColumnJobApplication;


$(document).on("keyup", "#searchFilterJobApplication", function (e) {
  e.preventDefault();
  e.stopPropagation();
  searchFilterJobApplication = $(this).val();
  pageNumberJobApplication = 1;
  GetJobApplicationsByStudent();
});

$(document).on("change", "#pageSizeJobApplication", function () {
  pageNumberJobApplication = 1;
  pageSizeJobApplication = $(this).val();
  GetJobApplicationsByStudent();
});

$(document).on("click", "#nextJobApplication", function () {
  pageNumberJobApplication = pageNumberJobApplication + 1;
  GetJobApplicationsByStudent();
});

$(document).on("click", "#previousJobApplication", function () {
  pageNumberJobApplication = pageNumberJobApplication - 1;
  GetJobApplicationsByStudent();
});

$(document).on("click", ".sort-order-jobappstudent", function () {
  sortOrderJobApplication = $(this).attr("data-sortorder");
  sortColumnJobApplication = $(this).attr("data-sortcolumn");
  GetJobApplicationsByStudent();
});

$(document).on("click", ".cancel-app-btn", function (e) {
  const applicationId = $(this).attr('data-applicationid');
  $("#applicationCancelSubmit").attr('data-applicationid', applicationId);
});

$(document).on("click", "#applicationCancelSubmit", function (e) {
  const applicationId = $(this).attr('data-applicationid');
  showSpinner();
  CancelJobApplicationStudent(applicationId);
});


function GetJobApplicationsByStudent() {
  $.ajax({
    url: "/JobApplication/ViewApplicationByStudentPaginated",
    type: "GET",
    data: {
      CurrentPage: pageNumberJobApplication,
      PageSize: pageSizeJobApplication,
      SearchFilter: searchFilterJobApplication,
      SortColumn: sortColumnJobApplication,
      SortOrder: sortOrderJobApplication
    },
    success: function (response) {
      $("#myApplicationsPaginatedData").html(response);
    },
    error: function (xhr, status, error) {
      console.warn(status);
      console.warn(xhr);
      console.warn(error);
    },
  });
}

function CancelJobApplicationStudent(applicationId) {
  $.ajax({
    url: "/JobApplication/CancelStudentApplicationSingular",
    type: "POST",
    data: {
      applicationId: applicationId
    },
    success: function (response) {
      if (response.success) {
        toastr.success(response.message);
      }
      else {
        toastr.error(response.message);
      }
      $("#cancelModalApplication").modal("hide");
      hideSpinner();
    },
    error: function (xhr, status, error) {
      console.warn(status);
      console.warn(xhr);
      console.warn(error);
    },
  });
}

function showSpinner() {
  $("#loader").show();
}

function hideSpinner() {
  $("#loader").hide();
}