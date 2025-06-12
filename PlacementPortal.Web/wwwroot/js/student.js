console.log(`Studnet js is working`);
var isInitialLoginStudent = false;

$(document).ready(function () {
  IsInitialLoginStudent();
  toastr.success("Page loaded");
});

$(document).on("click", ".form-tab-student", function () {
  $(".nav-link").removeClass("active");
  $(this).addClass("active");

  const selectedTab = $(this).data("tab");
  loadTabContent(selectedTab);

  console.log(selectedTab);
});

$(document).on("click", "#personalDetailsSubmit", function (e) {
  e.preventDefault();
  console.log("Personal Details form was submitted");
  let personalDetailsStudentForm = $("#PersonalDetailsStudentForm");
  $.validator.unobtrusive.parse(personalDetailsStudentForm);
  let personalDetailsStudentFormData = new FormData(
    personalDetailsStudentForm[0]
  );

  for (let pair of personalDetailsStudentFormData) {
    console.log(pair);
  }

  if (personalDetailsStudentForm.valid()) {
    console.log("Personal Details form is validated");
    AddStudentPersonalDetails(personalDetailsStudentFormData);
  }
});

$(document).on("click", "#StudentAcadmicDetailsFormSubmit", function (e) {
  e.preventDefault();
  let studentAcademicDetailsStudentForm = $("#StudentAcadmicDetailsForm");
  $.validator.unobtrusive.parse(studentAcademicDetailsStudentForm);
  let studentAcademicDetailsStudentFormData = new FormData(
    studentAcademicDetailsStudentForm[0]
  );

  for (let pair of studentAcademicDetailsStudentFormData) {
    console.log(pair);
  }

  if (studentAcademicDetailsStudentForm.valid()) {
    toastr.success("Student Details form was submitted");
    console.log("Personal Details form is validated");
    AddStudentAcademicDetails(studentAcademicDetailsStudentFormData);
  }
});

// $(document).on('click', '#addResumeUpload', function (e) {
//   e.preventDefault();
//   let studentAcademicDetailsStudentForm = $("#StudentAcadmicDetailsForm");
//   $.validator.unobtrusive.parse(studentAcademicDetailsStudentForm);
//   let studentAcademicDetailsStudentFormData = new FormData(
//     studentAcademicDetailsStudentForm[0]
//   );
//   console.log("Hello Hello you have clicked the upload resume button")
// })

$(document).on("click", "#navigateToUpdateStudent", function (e) {
  e.preventDefault();
  console.log("Go to update");
  RenderUpdateStudentDetailsEditPartialView();
});

$(document).on("click", "#navigateToStudentDetails", function (e) {
  e.preventDefault();
  console.log("Go back to student details");
  RenderStudentDetailsPartialView();
});

function AddResume(resumeFormData) {
  $.ajax({
    url: "/Student/UploadResume",
    type: "POST",
    data: resumeFormData,
    processData: false,
    contentType: false,
    success: function (response) {
      if (response.success) {
        toastr.success(response.message);
        loadTabContent(academic);
      } else {
        toastr.error(response.message);
      }
    },
    error: function (xhr, status, error) {
      alert("An error occurred: " + error);
    },
  });
}

function AddStudentPersonalDetails(personalDetailsStudentFormData) {
  $.ajax({
    url: "/Student/AddPersonalDetails",
    type: "POST",
    data: personalDetailsStudentFormData,
    processData: false,
    contentType: false,
    success: function (response) {
      if (response.success) {
        toastr.success(response.message);
        loadTabContent(academic);
      } else {
        toastr.error(response.message);
      }
    },
    error: function (xhr, status, error) {
      alert("An error occurred: " + error);
    },
  });
}

function AddStudentAcademicDetails(academicDetailsFormData) {
  $.ajax({
    url: "/Student/UpdateAcademicDetails",
    type: "POST",
    data: academicDetailsFormData,
    processData: false,
    contentType: false,
    success: function (response) {
      if (response.success) {
        toastr.success(response.message);
      } else {
        toastr.error(response.message);
      }
    },
    error: function (xhr, status, error) {
      alert("An error occurred: " + error);
    },
  });
}

function loadTabContent(tabName) {
  let url = "";

  if (isInitialLoginStudent) {
    if (tabName === "personal") {
      url = "/Student/PersonalDetails";
    } else if (tabName === "academic") {
      url = "/Student/AcademicDetails";
    }
  } else {
    if (tabName === "personal") {
      url = "/Student/GetPersonalDetails";
    } else if (tabName === "academic") {
      url = "/Student/GetAcademicDetails";
    }
  }

  $("#tabContent").html('<div class="text-center my-3">Loading...</div>');

  $.ajax({
    url: url,
    type: "GET",
    success: function (data) {
      console.log(data);
      $("#tabContent").html(data);
      if (tabName === "academic") {
        GetDepartmentsList();
      }
    },
    error: function (xhr, status, error) {
      console.error("Error loading " + tabName + " tab:", error);
      $("#tabContent").html(
        '<div class="text-danger">Error loading tab content.</div>'
      );
    },
  });
}

function IsInitialLoginStudent() {
  $.ajax({
    url: "/Student/CheckStudentProgress",
    type: "GET",
    data: {},
    success: function (data) {
      const isInitialLoginStudent = data.initialLogin;
      console.log("Initial Login:", isInitialLoginStudent);

      if (isInitialLoginStudent === true) {
        RenderStudentDetailsEditPartialView();
        console.log("The main partial view will be rendered");
      } else {
        RenderStudentDetailsPartialView();
      }
    },
    error: function (xhr, status, error) {
      console.error("Error checking student progress", error);
    },
  });
}

function RenderStudentDetailsEditPartialView() {
  $.ajax({
    url: "/Student/UpdateStudentDetails",
    type: "GET",
    data: {},
    success: function (data) {
      $("#StudentMain").html(data);
      loadTabContent("personal");
    },
    error: function (xhr, status, error) { },
  });
}

function RenderUpdateStudentDetailsEditPartialView() {
  $.ajax({
    url: "/Student/UpdateStudentDetails",
    type: "GET",
    data: {},
    success: function (data) {
      $("#StudentMain").html(data);
      loadTabContent("personal");
    },
    error: function (xhr, status, error) { },
  });
}

function RenderStudentDetailsPartialView() {
  $.ajax({
    url: "/Student/GetStudentData",
    type: "GET",
    data: {},
    success: function (data) {
      $("#StudentMain").html(data);
    },
    error: function (xhr, status, error) { },
  });
}

function GetDepartmentsList() {
  $.ajax({
    url: "/Student/GetDepartments",
    type: "GET",
    success: function (data) {
      let selectHtml = $("#selectDepartmentStudent");
      selectHtml.empty();

      selectHtml.append('<option value="">Select Department</option>');

      data.departments.forEach((dept) => {
        selectHtml.append(`<option value="${dept.id}">${dept.name}</option>`);
      });
      if (!isInitialLoginStudent) {
        GetDepartmentIdForStudent();
      }
    },
    error: function () {
      console.error("Failed to fetch department list");
    },
  });
}

function GetDepartmentIdForStudent() {
  $.ajax({
    url: "/Student/GetDepartmentForStudent",
    type: "GET",
    success: function (data) {
      console.log(data);
      let selectHtml = $("#selectDepartmentStudent");
      selectHtml.val(data.departmentId);
    },
    error: function () {
      console.error("Failed to fetch department list");
    },
  });
}

function LoadUpdateStudentsPartialView() {
  $.ajax({
    url: "/Student/GetStudentData",
    type: "GET",
    data: {},
    success: function (data) {
      $("#StudentMain").html(data);
      console.log(data);
      loadTabContent("personal");
    },
    error: function (xhr, status, error) { },
  });
}

// $(document).on('click', ".product-addedit", function (e) {
//     e.preventDefault();
//     const productId = $(this).data("productid");
//     let productAddEditForm = $("#ProductAddEditForm");
//     $.validator.unobtrusive.parse(productAddEditForm);
//     let ProductAddEditFormData = new FormData(productAddEditForm[0]);

//     for (let pair of ProductAddEditFormData) {
//       if (pair[0] == "Category") {
//         categoryToBeRedirected = pair[1]
//       }
//     }

//     if (productAddEditForm.valid()) {
//       productId <= 0 ? AddProduct(ProductAddEditFormData) : UpdateProduct(ProductAddEditFormData);
//     }
//   })

// function RenderStudentDetailsEditPartialView() {
//     $.ajax({
//         url: "/Student/UpdateStudentData",
//         type: "GET",
//         data: {},
//         success: function (data) {
//             $("#StudentMain").html(data);
//             console.log(data)
//             // loadTabContent('personal');
//             // console.log(`Initial Login Status of Student : ${data.initialLogin}`);
//         },
//         error: function (xhr, status, error) {
//             // $("#TabContentCategory").html("<h3>No Data Found</h3>");
//         },
//     });
// }

// $('#personal').load('/Student/PersonalDetails');

//             // Handle tab clicks
//             $('button[data-bs-toggle="tab"]').on('shown.bs.tab', function (e) {

//                 var targetId = $(e.target).attr('data-bs-target');
//                 if ($(targetId).is(':empty')) {
//                     // Determine which content to load
//                     let url = '';
//                     if (targetId === '#personal') {
//                         url = '/Student/PersonalDetails';
//                     } else if (targetId === '#academic') {
//                         url = '/Student/AcademicDetails';
//                     }

//                     // Load the partial view via AJAX
//                     if (url !== '') {
//                         $(targetId).load(url);
//                     }
//                 }
//                 console.log("Tab clicked:", targetId);
// console.log("Loading URL:", url);
//             });

// @section Scripts {
//     <script>
//         $(document).ready(function () {
//             // Load default tab content on first load
//             $('#personal').load('/Student/PersonalDetails');

//             // Handle tab clicks
//             $('button[data-bs-toggle="tab"]').on('shown.bs.tab', function (e) {
//                 var targetId = $(e.target).attr('data-bs-target');
//                 if ($(targetId).is(':empty')) {
//                     // Determine which content to load
//                     let url = '';
//                     if (targetId === '#personal') {
//                         url = '/Student/PersonalDetails';
//                     } else if (targetId === '#academic') {
//                         url = '/Student/AcademicDetails';
//                     }

//                     // Load the partial view via AJAX
//                     if (url !== '') {
//                         $(targetId).load(url);
//                     }
//                 }
//             });
//         });
//     </script>
//     }

// function GetDepartmentsList() {
//     $.ajax({
//         url: "/Student/GetDepartments",
//         type: "GET",
//         data: {},
//         success: function (data) {
//             console.log(data);
//             let selectHtml = $("#selectDepartmentStudent");
//             let optionDiv = '' ;
//             data.departments.forEach(department => {
//                  optionDiv += `<option value="${department.id}">${department.name}</option>`;
//             });
//             selectHtml.append(optionDiv);
//             console.log(optionDiv)
//         },
//         error: function (xhr, status, error) {
//             console.error('Failed to fetch the dropdown data');
//         },
//     });
// }
