$(document).ready(function () {
  GetResumesPaginated();
});
let searchFilterResumeList = $("#searchFilterResumeList").val();
let pageSizeResumeList = 5;
let pageNumberResumeList = 1;
let sortColumnResumeList;
let sortOrderResumeList;

$(document).on("keyup", "#searchFilterResumeList", function (e) {
  e.preventDefault();
  e.stopPropagation();
  searchFilterResumeList = $(this).val();
  pageNumberResumeList = 1;
  GetResumesPaginated();
});

$(document).on("change", "#pageSizeResumeList", function () {
  pageNumberResumeList = 1;
  pageSizeResumeList = $(this).val();
  GetResumesPaginated();
});

$(document).on("click", "#nextResumeList", function () {
  pageNumberResumeList = pageNumberResumeList + 1;
  GetResumesPaginated();
});

$(document).on("click", "#previousResumeList", function () {
  pageNumberResumeList = pageNumberResumeList - 1;
  GetJobApplicationsByStudent();
});

$(document).on("click", ".sort-order-resume", function () {
  sortOrderResumeList = $(this).attr("data-sortorder");
  sortColumnResumeList = $(this).attr("data-sortcolumn");
  console.log(`It is being clicked`)
  GetResumesPaginated();
})

function GetResumesPaginated() {
  $.ajax({
    url: "/Resume/GetResumesPaginated",
    type: "Post",
    data: {
      CurrentPage: pageNumberResumeList,
      PageSize: pageSizeResumeList,
      SearchFilter: searchFilterResumeList,
      SortOrder : sortOrderResumeList,
      SortColumn : sortColumnResumeList
    },
    success: function (response) {
      if (response.success == false) {
        toastr.error(response.message);
      }
      $("#paginatedResumeList").html(response);
    },
    error: function (xhr, status, error) {
      console.warn(status);
      console.warn(xhr);
      console.warn(error);
    },
  });
}
