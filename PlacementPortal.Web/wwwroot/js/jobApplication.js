$(document).ready(function () {
  GetJobApplicationsByStudent();
});
let searchFilterJobApplication = $("#searchFilterJobApplication").val();
let pageSizeJobApplication = 5;
let pageNumberJobApplication = 1;

$(document).on("keyup", "#searchFilterJobApplication", function (e) {
  e.preventDefault();
  e.stopPropagation();
  searchFilterJobApplication = $(this).val();
  pageNumberJobApplication = 1;
  GetJobApplicationsByStudent();
});

// Item Size Dropdown
$(document).on("change", "#pageSize", function () {
  pageNumberJobApplication = 1;
  pageSizeJobApplication = $(this).val();
  GetJobApplicationsByStudent();
});

// Next Page Button in Pagination
$(document).on("click", "#next", function () {
  pageNumberJobApplication = pageNumberJobApplication + 1;
  GetJobApplicationsByStudent();
});

// Previous Page Button in Pagination
$(document).on("click", "#previous", function () {
  pageNumberJobApplication = pageNumberJobApplication - 1;
  GetJobApplicationsByStudent();
});

function GetJobApplicationsByStudent() {
  $.ajax({
    url: "/JobApplication/ViewApplicationByStudentPaginated",
    type: "GET",
    data: {
      CurrentPage: pageNumberJobApplication,
      PageSize: pageSizeJobApplication,
      SearchFilter: searchFilterJobApplication,
    },
    success: function (response) {
      $("#myApplicationsPaginatedData").html(response);
      GetCompaniesList();
    },
    error: function (xhr, status, error) {
      console.warn(status);
      console.warn(xhr);
      console.warn(error);
    },
  });
}
