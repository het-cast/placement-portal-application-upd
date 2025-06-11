const jobListingRowsContainer = $("#companyProfileFormRows");
let CompanyProfileAddedId = 0;
let uniqueKeys = [];
let currentlyUpdatingCompanyId;
const jobListingFormTemplate = `
<div class="row row-cols-5 mb-3 job-profile-row">
                    
                    <div class="col-12 col-md mb-2 mb-md-0">
                        <div class="form-floating mb-1">
                                <select class="form-select" name="jobDomain">
                                    <option value="">Select Job Domain / Industry</option>
                                    <option value="IT">Computer Science</option>
                                    <option value="ECE">Electronics and Comm.</option>
                                    <option value="MECH">Mechanical Engg.</option>
                                    <option value="ELECTRICAL">Electical Engg.</option>
                                    <option value="AUTOMOBILE">Automobile</option>
                                    <option value="PRINTING">Printing</option>
                                    <option value="CIVIL">Civil</option>
                                    <option value="TEXTILE">Textile</option>

                                </select>
                                <label for="selectSSCBoardStudent">Job Domain / Industry</label>
                                <span class="text-danger"></span>
                            </div>
                    </div>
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
                    </div>
`;

$(document).ready(function () {
  const funcName = localStorage.getItem("PartialViewFunctionName");
  const param = localStorage.getItem("PartialViewFunctionParams");

  if (funcName && typeof window[funcName] === "function") {
    window[funcName](param); // Call function dynamically
  }
  GetCompaniesList();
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

  uniqueKeys = [];
  let isValid = true;
  const jobListings = [];

  const companyId = 1;
  const applicationStartDate = $("#applicationStartDate").val();
  const applicationEndDate = $("#applicationEndDate").val();
  const minCgpaRequired = parseFloat($("#minimumCGPAReq").val());
  const maxBacklogsAllowed = parseInt($("#minimumBacksAllowed").val());

  // Validating general form fields
  if (!applicationStartDate || !applicationEndDate || isNaN(minCgpaRequired) || isNaN(maxBacklogsAllowed)) {
    toastr.error("Please fill out all required company details (dates, CGPA, backlogs).");
    return;
  }

  $(".job-profile-row").each(function () {
    const $row = $(this);
    const jobProfile = $row.find("input[name='jobProfile']").val().trim();
    const jobDomain = $row.find("select[name='jobDomain']").val().trim();
    const minSalary = parseFloat($row.find("input[name='minSalary']").val());
    const maxSalary = parseFloat($row.find("input[name='maxSalary']").val());
    const salaryUnit = $row.find("input[name='salaryUnit']").val().trim();
    const positionId = $row.data("position-id") || 0;

    // removing all the prev styles
    $row.find("input, select").removeClass("is-invalid");

    // Initial Validations (Then I will change later)
    if (!jobProfile || !jobDomain || isNaN(minSalary) || isNaN(maxSalary) || !salaryUnit) {
      toastr.error("Please fill out all fields in each job listing.");
      $row.find("input, select").each(function () {
        if (!$(this).val().trim()) {
          $(this).addClass("is-invalid");
        }
      });
      isValid = false;
      return false;
    }

    const uniqueKey = `${jobProfile.toLowerCase()}-${jobDomain.toLowerCase()}`;

    if (uniqueKeys.includes(uniqueKey)) {
      toastr.error(`Duplicate job profile found: ${jobProfile} (${jobDomain})`);
      $row.find("input[name='jobProfile']").addClass("is-invalid");
      isValid = false;
      return false;
    }

    uniqueKeys.push(uniqueKey);
    $row.attr("data-uniquekey", uniqueKey);

    jobListings.push({
      CompanyId: companyId,
      UniqueGeneratedKey: uniqueKey,
      JobDomain: jobDomain,
      JobProfie: jobProfile,
      ApplicationStartDate: applicationStartDate,
      ApplicationEndDate: applicationEndDate,
      MinCgpaRequired: minCgpaRequired,
      MaxBacklogsAllowed: maxBacklogsAllowed,
      MinimumSalary: minSalary,
      MaximumSalary: maxSalary,
      SalaryUnit: salaryUnit
    });
  });

  const JobProfileData = {
    companyId: parseInt(companyId),
    JobListings: jobListings
  }

  if (!isValid) return;

  if (jobListings.length === 0) {
    toastr.warning("Please enter at least one valid job listing.");
    return;
  }

  console.log("Prepared Job Listings: ", jobListings);

  $.ajax({
    url: "/TPO/AddJobListings",
    method: "POST",
    data: JobProfileData,
    success: function (response) {
      if (response.success) {
        toastr.success("Job listings saved successfully.");
        // Optional: Reset form
      } else {
        toastr.error(response.message || "Failed to save listings.");
      }
    },
    error: function () {
      toastr.error("An error occurred while saving job listings.");
    },
  });
});

$(document).on("click", "#updateCompanyProfile", function (e) {
  e.preventDefault();
  const companyId = $(this).attr("data-companyid");
  currentlyUpdatingCompanyId = companyId;
  console.log("Edit button was clicked for company Id : ", companyId);
  localStorage.setItem("PartialViewFunctionName", `RenderUpdateCompanyProfileForm`);
  localStorage.setItem("PartialViewFunctionParams", `${companyId}`);
  RenderUpdateCompanyProfileForm(companyId);
});


// $(document).on("click", "#saveJobProfiles", function (e) {
//   e.preventDefault();
//   uniqueKeys = [];
//   let isValid = true;
//   const jobListings = [];

//   // This again appends all the unique keys as in the logic last one was missing
//   $(".job-profile-row").each(function () {
//     const jobProfile = $(this).find("input[name='jobProfile']").val();
//     const jobDomain = $(this).find("select[name='jobDomain']").val();
//     const uniqueKeyGenerated = `${jobProfile.trim().toLowerCase()}-${jobDomain.trim().toLowerCase()}`;
//     $(this).attr("data-uniquekey", uniqueKeyGenerated);
//   });

//   const companyId = CompanyProfileAddedId; // From previous step (global variable)
//   const applicationStartDate = $("#applicationStartDate").val();
//   const applicationEndDate = $("#applicationEndDate").val();
//   const minCgpaRequired = parseFloat($("#minimumCGPAReq").val());
//   const maxBacklogsAllowed = parseInt($("#minimumBacksAllowed").val());



//   // if (!applicationStartDate || !applicationEndDate || isNaN(minCgpaRequired) || isNaN(maxBacklogsAllowed)) {
//   //   toastr.error("Please fill out all required company details (dates, CGPA, backlogs).");
//   //   return;
//   // }

//   $(".job-profile-row").each(function () {
//     const positionId = $(this).data("position-id") || 0; // Replace with actual ID if needed
//     const uniqueKeyGenerated = $(this).attr("data-uniquekey");
//     const jobProfile = $(this).find("input[name='jobProfile']").val();
//     const jobDomain = $(this).find("select[name='jobDomain']").val();
//     const minSalary = parseFloat($(this).find("input[name='minSalary']").val());
//     const maxSalary = parseFloat($(this).find("input[name='maxSalary']").val());
//     const salaryUnit = $(this).find("input[name='salaryUnit']").val();

//     console.log(jobDomain);
//     console.log(jobProfile);

//     // Make sure essential fields exist
//     if (jobProfile && jobDomain) {
//       const listing = {
//         uniqueKeyGenerated,
//         jobDomain,
//         jobProfile,
//         companyId,
//         positionId,
//         applicationStartDate,
//         applicationEndDate,
//         minCgpaRequired,
//         maxBacklogsAllowed,
//         minimumSalary: minSalary,
//         maximumSalary: maxSalary,
//         salaryUnit,
//       };

//       jobListings.push(listing);
//     }
//   });

//   //   if (jobListings.length === 0) {
//   //     toastr.warning("Please enter at least one job listing.");
//   //     return;
//   //   }

//   console.log(jobListings);
//   return;

//   // 🔁 Submit job listings to backend
//   $.ajax({
//     url: "/TPO/AddJobListings",
//     method: "POST",
//     contentType: "application/json",
//     data: JSON.stringify(jobListings),
//     success: function (response) {
//       if (response.success) {
//         toastr.success("Job listings saved successfully.");
//         // Optionally reset form
//       } else {
//         toastr.error(response.message || "Failed to save listings.");
//       }
//     },
//     error: function () {
//       toastr.error("An error occurred while saving job listings.");
//     },
//   });
// });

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
        CompanyProfileAddedId = response.companyId;
        // console.log(response);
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
});

function RenderCompanyLists() {
  console.log("ewr");
  $.ajax({
    url: "/TPO/RenderCompaniesList",
    type: "GET",
    success: function (data) {
      $("#TPOMainContainer").html(data);
    },
    error: function (xhr, status, error) {
      alert("An error occurred: " + error);
    },
  });
}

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

function RenderUpdateCompanyProfileForm(companyId) {
  console.log(`Updating has to have take place`);
  $.ajax({
    url: "/TPO/RenderUpdateCompanyProfile",
    data: {
      CompanyId: companyId
    },
    type: "GET",
    success: function (data) {
      // console.log(data);
      $("#TPOMainContainer").html(data);
      toastr.success("It should have been added")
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
