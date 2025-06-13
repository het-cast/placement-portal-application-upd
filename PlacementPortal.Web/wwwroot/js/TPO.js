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
                                <label for="selectSSCBoardStudent">Domain</label>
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

// $(document).ready(function () {
//   const funcName = localStorage.getItem("PartialViewFunctionName");
//   const param = localStorage.getItem("PartialViewFunctionParams");

//   if (funcName && typeof window[funcName] === "function") {
//     window[funcName](param); // Call function dynamically
//   }
//   GetCompaniesList();
// });

$(document).ready(function () {
  const funcName = localStorage.getItem("PartialViewFunctionName");
  const param = localStorage.getItem("PartialViewFunctionParams");

  console.log(funcName);
  console.log(param)

  if (funcName && typeof window[funcName] === "function") {
      window[funcName](param); // Call function dynamically
  }
  GetCompaniesListMain();
});

$(document).on("click", ".delete-job-profile", function () {
  console.log("You have clicked on delete icon");
  $(this).closest(".job-profile-row").remove();
});

$(document).on("click", ".delete-job-profile-update", function () {
  console.log("You have clicked on delete icon for this update thing");

  $(this).closest(".job-profile-row").remove();
});

$(document).on("click", "#companyProfileFormNavigation", function () {
  console.log("form shjould oopen");
  RenderCompanyProfileForm();
});

$(document).on("click", "#SaveCompanyAndNavigateJob", function (e) {
  e.preventDefault();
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
  const maxBacklogsAllowed = parseInt($("#maximumBacksAllowed").val());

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

  if ($(this).attr("data-submittype") == "Add") {
    AddJobProfiles(JobProfileData);
  }
  else {
    UpdateJobProfiles(JobProfileData);
  }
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

$(document).on("click", "#updateCompanyProfileSubmit", function (e) {
  e.preventDefault();
  const companyId = $(this).attr("data-companyid");
  let companyProfileForm = $("#CompanyProfileForm");
  $.validator.unobtrusive.parse(companyProfileForm);
  let companyProfileFormData = new FormData(companyProfileForm[0]);
  companyProfileFormData.append("companyId", companyId);

  for (let pair of companyProfileFormData) {
    console.log(pair);
  }

  if (companyProfileForm.valid()) {
    console.log("Company Profile form was validated");
    UpdateCompanyProfileDetails(companyProfileFormData);
  }
});

$(document).on("click", "#updateCompanyJobListings", async function () {
  const companyIdToBeUpdated = parseInt($(this).attr("data-companyid"));
  console.log(companyIdToBeUpdated);
  console.log(typeof (companyIdToBeUpdated));
  RenderCompanyJobListingsForm();
  const data = await GetJobListingByCompanyData(companyIdToBeUpdated);
  await UpdateListingsFormWithData(data);
})

function AddJobProfiles(JobProfileData) {
  $.ajax({
    url: "/Company/AddJobListings",
    method: "POST",
    data: JobProfileData,
    success: function (response) {
      if (response.success) {
        GetCompaniesList();
      } else {
        toastr.error(response.message || "Failed to save listings.");
      }
    },
    error: function () {
      toastr.error("An error occurred while saving job listings.");
    },
  });
}

function UpdateJobProfiles(JobProfileData) {
  $.ajax({
    url: "/Company/UpdateJobListings",
    method: "POST",
    data: JobProfileData,
    success: function (response) {
      if (response.success) {
        toastr.success("Job listings Updated successfully.");
        ResetStorageandRenderInitialView();
        // Optional: Reset form
      } else {
        toastr.error(response.message || "Failed to save listings.");
      }
    },
    error: function () {
      toastr.error("An error occurred while saving job listings.");
    },
  });
}

function SaveCompanyProfileDetails(companyProfileFormData) {
  $.ajax({
    url: "/Company/AddComapanyProfile",
    type: "POST",
    data: companyProfileFormData,
    processData: false,
    contentType: false,
    success: function (response) {
      if (response.success) {
        toastr.success(response.message);
        CompanyProfileAddedId = response.companyId;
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

function UpdateCompanyProfileDetails(companyProfileFormData) {
  $.ajax({
    url: "/Company/UpdateCompanyProfile",
    type: "POST",
    data: companyProfileFormData,
    processData: false,
    contentType: false,
    success: function (response) {
      if (response.success) {
        toastr.success(response.message);
        ResetStorageandRenderInitialView();
        // GetCompaniesList();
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
    url: "/Company/RenderCompaniesList",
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
    url: "/Company/RenderCompanyProfileForm",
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
    url: "/Company/RenderUpdateCompanyProfile",
    data: {
      CompanyId: companyId
    },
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
    url: "/Company/RenderJobListingForm",
    type: "GET",
    success: function (data) {
      $("#TPOMainContainer").html(data);
    },
    error: function (xhr, status, error) {
      alert("An error occurred: " + error);
    },
  });
}

function GetJobListingsByCompany(companyId) {
  console.log(`The coimpany id is ${companyId}`)
  return new Promise((resolve, reject) => {
    $.ajax({
      url: "/Company/GetJobListings",
      type: "POST",
      data: { companyId: companyId },
      success: function (data) {
        resolve(data);
      },
      error: function (xhr, status, error) {
        reject(0);
      },
    });
  })
};

async function GetJobListingByCompanyData(companyId) {
  const jsonData = await GetJobListingsByCompany(companyId);
  return companyId == 0 ? null : jsonData.data;
}

async function UpdateListingsFormWithData(data) {

  const jobListings = data;
  console.log("This function was called");
  console.log(data)
  await $('#applicationEndDate').val(data[0].applicationEndDate);
  $('#applicationStartDate').val(data[0].applicationStartDate);
  $('#minimumCGPAReq').val(data[0].minCgpaRequired);
  $('#maximumBacksAllowed').val(data[0].maxBacklogsAllowed);

  jobListings.forEach((job, index) => {
    const rowHtml = `
    <div class="row row-cols-5 mb-3 job-profile-row" data-uniquekey="${job.uniqueGeneratedKey}"> 
      <div class="col-12 col-md mb-2 mb-md-0">
        <div class="form-floating mb-1">
          <select class="form-select" name="jobDomain">
            <option value="">Select Job Domain / Industry</option>
            <option value="IT" ${job.jobDomain === "IT" ? "selected" : ""}>Computer Science</option>
            <option value="ECE" ${job.jobDomain === "ECE" ? "selected" : ""}>Electronics and Comm.</option>
            <option value="MECH" ${job.jobDomain === "MECH" ? "selected" : ""}>Mechanical Engg.</option>
            <option value="ELECTRICAL" ${job.jobDomain === "ELECTRICAL" ? "selected" : ""}>Electrical Engg.</option>
            <option value="AUTOMOBILE" ${job.jobDomain === "AUTOMOBILE" ? "selected" : ""}>Automobile</option>
            <option value="PRINTING" ${job.jobDomain === "PRINTING" ? "selected" : ""}>Printing</option>
            <option value="CIVIL" ${job.jobDomain === "CIVIL" ? "selected" : ""}>Civil</option>
            <option value="TEXTILE" ${job.jobDomain === "TEXTILE" ? "selected" : ""}>Textile</option>
          </select>
          <label>Domain</label>
        </div>
      </div>

      <div class="col-12 col-md mb-2 mb-md-0">
        <div class="form-floating mb-1">
          <input type="text" class="form-control" name="jobProfile" value="${job.jobProfie}" />
          <label>Job Profile</label>
        </div>
      </div>

      <div class="col-12 col-md mb-2 mb-md-0">
        <div class="form-floating mb-1">
          <input type="text" class="form-control" name="minSalary" value="${job.minimumSalary}" />
          <label>Min. Salary</label>
        </div>
      </div>

      <div class="col-12 col-md mb-2 mb-md-0">
        <div class="form-floating mb-1">
          <input type="text" class="form-control" name="maxSalary" value="${job.maximumSalary}" />
          <label>Max. Salary</label>
        </div>
      </div>

      <div class="col-12 col-md mb-2 mb-md-0">
        <div class="form-floating mb-1">
          <input type="text" class="form-control" name="salaryUnit" value="${job.salaryUnit}" />
          <label>Salary Unit</label>
        </div>
      </div>

      <div class="d-flex align-items-center" style="width: 50px;">
        <button class="btn delete-job-profile-update" type="button">
          <i class="fas fa-trash-alt"></i>
        </button>
      </div>
    </div>
    `;
    $('#companyProfileFormRows').append(rowHtml);
  });
  $('#saveJobProfiles').attr("data-submittype", 'Update');


}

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
