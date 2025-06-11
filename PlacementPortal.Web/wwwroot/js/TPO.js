console.log("Training and Placement Officer Javascript is working");
const jobListingRowsContainer = $("#companyProfileFormRows");
let CompanyProfileAddedId = 0;
const jobListingFormTemplate = `
<div class="col-12 col-md mb-2 mb-md-0">
                        <div class="form-floating mb-1">
                            <input type="text" class="form-control" name="jobProfile"
                                placeholder="Enrollment Number : ">
                            <label for="enrollmentNumber">Job Profile</label>
                            <span class="text-danger"></span>
                        </div>
                    </div>
                    <div class="col-12 col-md mb-2 mb-md-0">
                        <div class="form-floating mb-1">
                            <input type="text" class="form-control" name="jobDomain" placeholder="Enrollment Number : ">
                            <label for="enrollmentNumber">Job Domain</label>
                            <span class="text-danger"></span>
                        </div>
                    </div>
                    <div class="col-12 col-md mb-2 mb-md-0">
                        <div class="form-floating mb-1">
                            <input type="text" class="form-control" name="minSalary" placeholder="Enrollment Number : ">
                            <label for="enrollmentNumber">Min. Salary</label>
                            <span class="text-danger"></span>
                        </div>
                    </div>
                    <div class="col-12 col-md mb-2 mb-md-0">
                        <div class="form-floating mb-1">
                            <input type="text" class="form-control" name="maxSalary" placeholder="Enrollment Number : ">
                            <label for="enrollmentNumber">Max. Salary</label>
                            <span class="text-danger"></span>
                        </div>
                    </div>
                    <div class="col-12 col-md mb-2 mb-md-0">
                        <div class="form-floating mb-1">
                            <input type="text" class="form-control" name="salaryUnit"
                                placeholder="Enrollment Number : ">
                            <label for="enrollmentNumber">Salary Unit</label>
                            <span class="text-danger"></span>
                        </div>
                    </div>
                    <div class=" d-flex align-items-center" style="width: 50px;">
                        <button class="btn delete-job-profile" type="button">
                            <i class="fas fa-trash-alt"></i>
                        </button>
                    </div>
`;
// const jobListingFormTemplate = `
// <div class="row row-cols-5 mb-3 job-profile-row">
//                     <div class="col-12 col-md mb-2 mb-md-0">
//                         <div class="form-floating mb-1">
//                             <input type="text" class="form-control" id="enrollmentNumber"
//                                 placeholder="Enrollment Number : ">
//                             <label for="enrollmentNumber">Job Profile</label>
//                             <span class="text-danger"></span>
//                         </div>
//                     </div>
//                     <div class="col-12 col-md mb-2 mb-md-0">
//                         <div class="form-floating mb-1">
//                             <input type="text" class="form-control" id="enrollmentNumber"
//                                 placeholder="Enrollment Number : ">
//                             <label for="enrollmentNumber">Job Domain</label>
//                             <span class="text-danger"></span>
//                         </div>
//                     </div>
//                     <div class="col-12 col-md mb-2 mb-md-0">
//                         <div class="form-floating mb-1">
//                             <input type="text" class="form-control" id="enrollmentNumber"
//                                 placeholder="Enrollment Number : ">
//                             <label for="enrollmentNumber">Min. Salary</label>
//                             <span class="text-danger"></span>
//                         </div>
//                     </div>
//                     <div class="col-12 col-md mb-2 mb-md-0">
//                         <div class="form-floating mb-1">
//                             <input type="text" class="form-control" id="enrollmentNumber"
//                                 placeholder="Enrollment Number : ">
//                             <label for="enrollmentNumber">Max. Salary</label>
//                             <span class="text-danger"></span>
//                         </div>
//                     </div>
//                     <div class="col-12 col-md mb-2 mb-md-0">
//                         <div class="form-floating mb-1">
//                             <input type="text" class="form-control" id="enrollmentNumber"
//                                 placeholder="Enrollment Number : ">
//                             <label for="enrollmentNumber">Salary Unit</label>
//                             <span class="text-danger"></span>
//                         </div>
//                     </div>
//                     <div class=" d-flex align-items-center" style="width: 50px;">
//                         <button class="btn delete-job-profile" type="button">
//                             <i class="fas fa-trash-alt"></i>
//                         </button>
//                     </div>
// </div>
// `;

$(document).ready(function () {
  RenderCompanyJobListingsForm();
});

$(document).on("click", ".delete-job-profile", function () {
  console.log("You have clicked on delete icon");
  $(this).closest(".job-profile-row").remove();
});

$(document).on("click", "#companyProfileFormNavigation", function () {
  console.log("form shjould oopen");
  RenderCompanyProfileForm();
});

$(document).on("click", "#SaveCompanyAndNavigateJob", function (e) {
  e.preventDefault();
  //   CompanyProfileAddedId = SaveCompanyProfileDetails();

  console.log("Company profile form was submitted");
  let companyProfileForm = $("#CompanyProfileForm");
  $.validator.unobtrusive.parse(companyProfileForm);
  let companyProfileFormData = new FormData(companyProfileForm[0]);

  for (let pair of companyProfileFormData) {
    console.log(pair);
  }

  if (companyProfileForm.valid()) {
    console.log("Company Profile form was validated");
    SaveCompanyProfileDetails(companyProfileFormData);
  }
});

$(document).on("click", "#saveJobProfiles", function (e) {
  e.preventDefault();

  const companyId = CompanyProfileAddedId; // From previous step (global variable)

  const applicationStartDate = $("#applicationStartDate").val();
  const applicationEndDate = $("#applicationEndDate").val();
  const minCgpaRequired = parseFloat($("#minimumCGPAReq").val());
  const maxBacklogsAllowed = parseInt($("#minimumBacksAllowed").val());

  const jobListings = [];

  $(".job-profile-row").each(function () {
    const positionId = $(this).data("position-id") || 0; // Replace with actual ID if needed

    const jobProfile = $(this).find("input[name='jobProfile']").val();
    const jobDomain = $(this).find("input[name='jobDomain']").val();
    const minSalary = parseFloat($(this).find("input[name='minSalary']").val());
    const maxSalary = parseFloat($(this).find("input[name='maxSalary']").val());
    const salaryUnit = $(this).find("input[name='salaryUnit']").val();

    console.log(jobDomain);
    console.log(jobProfile);

    // Make sure essential fields exist
    if (jobProfile && jobDomain) {
      const listing = {
        companyId,
        positionId,
        applicationStartDate,
        applicationEndDate,
        minCgpaRequired,
        maxBacklogsAllowed,
        minimumSalary: minSalary,
        maximumSalary: maxSalary,
        salaryUnit,
      };

      jobListings.push(listing);
    }
  });

  //   if (jobListings.length === 0) {
  //     toastr.warning("Please enter at least one job listing.");
  //     return;
  //   }

  console.log(jobListings);
  return;

  // 🔁 Submit job listings to backend
  $.ajax({
    url: "/TPO/AddJobListings",
    method: "POST",
    contentType: "application/json",
    data: JSON.stringify(jobListings),
    success: function (response) {
      if (response.success) {
        toastr.success("Job listings saved successfully.");
        // Optionally reset form
      } else {
        toastr.error(response.message || "Failed to save listings.");
      }
    },
    error: function () {
      toastr.error("An error occurred while saving job listings.");
    },
  });
});

function SaveCompanyProfileDetails(companyProfileFormData) {
  $.ajax({
    url: "/TPO/AddComapanyProfile",
    type: "POST",
    data: companyProfileFormData,
    processData: false,
    contentType: false,
    success: function (response) {
      if (response.success) {
        toastr.success(response.message);
        CompanyProfileAddedId = response.Data;
        console.log(response);
        console.log(`Company added and its id is : ${CompanyProfileAddedId}`);
        RenderCompanyJobListingsForm();
      } else {
        toastr.error(response.message);
      }
    },
    error: function (xhr, status, error) {
      alert("An error occurred: " + error);
    },
  });
}

$(document).on("click", "#addNewJobListing", function () {
  console.log(`New Job Listing has to be added`);
  $("#companyProfileFormRows").append(jobListingFormTemplate);
  // jobListingRowsContainer.append(jobListingFormTemplate);
  console.log(`Template should have to be added till now`);
});

function RenderCompanyProfileForm() {
  console.log("ewr");
  $.ajax({
    url: "/TPO/RenderCompanyProfileForm",
    type: "GET",
    success: function (data) {
      $("#TPOMainContainer").html(data);
    },
    error: function (xhr, status, error) {
      alert("An error occurred: " + error);
    },
  });
}

function RenderCompanyJobListingsForm() {
  $.ajax({
    url: "/TPO/RenderJobListingForm",
    type: "GET",
    success: function (data) {
      $("#TPOMainContainer").html(data);
    },
    error: function (xhr, status, error) {
      alert("An error occurred: " + error);
    },
  });
}
