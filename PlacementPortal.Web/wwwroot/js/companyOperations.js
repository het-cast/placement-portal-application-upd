const jobListingRowsContainer = $("#companyProfileFormRows");
let CompanyProfileAddedId = 0;
let uniqueKeys = [];
let currentlyUpdatingCompanyId;
let currentlyUpdatedJobListingCompanyId;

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

// window.addEventListener("hashchange", function () {
//   location.reload(); 
// });

// This function checks the has from the url and redirects to that page if present;
async function HashRedirection(hash) {
  if (hash.startsWith("#edit-jobs-")) {
    toastr.error("Edit edit hash")
    const companyId = parseInt(hash.replace("#edit-jobs-", ""));
    if (!isNaN(companyId)) {
      await RenderJobListingFormWithData(companyId)
    }
    return
  }
  if(!isStringNullOrEmpty(hash)){
    GetCompaniesListMain();
  }
  
}

function isStringNullOrEmpty(str) {
  return str === null || str === undefined || str.trim() === "";
}

$(document).ready(async function () {
  const hash = window.location.hash;
  console.log()
  if(!isStringNullOrEmpty(hash)){
    HashRedirection(hash);
    return;
  }
  GetCompaniesListMain();
  

  // if (hash.startsWith("#edit-jobs-")) {
  //   const companyId = parseInt(hash.replace("#edit-jobs-", ""));
  //   if (!isNaN(companyId)) {
  //     await RenderJobListingFormWithData(companyId)
  //   }
  //   return
  // }

  // Below thing I have used for concept of History API that is used in SPA's
  // const url = new URL(window.location.href);
  // const pathSegments = url.pathname.split('/').filter(Boolean);
  // console.log(pathSegments);
  // if (pathSegments[0] === 'company' && pathSegments[2] === 'edit-job-listings') {
  //   const companyId = parseInt(pathSegments[1]);
  //   if (!isNaN(companyId)) {
  //     RenderJobListingFormWithData(companyId)
  //   }
  // }

  // Below is local storage thing
  const funcName = localStorage.getItem("PartialViewFunctionName");
  const param = localStorage.getItem("PartialViewFunctionParams");

  console.log(funcName);
  console.log(param);

  if (funcName && typeof window[funcName] === "function") {
    window[funcName](param); // Call function dynamically
  }
  
});

$(document).on("click", ".delete-job-profile", function () {
  $(this).closest(".job-profile-row").remove();
});

$(document).on("click", ".delete-job-profile-update", function () {
  $(this).closest(".job-profile-row").remove();
});

$(document).on("click", "#companyProfileFormNavigation", function () {
  RenderCompanyProfileForm();
});

$(document).on("click", "#SaveCompanyAndNavigateJob", function (e) {
  e.preventDefault();
  let companyProfileForm = $("#CompanyProfileForm");
  $.validator.unobtrusive.parse(companyProfileForm);
  let companyProfileFormData = new FormData(companyProfileForm[0]);

  if (companyProfileForm.valid()) {
    SaveCompanyProfileDetails(companyProfileFormData);
  }
});

$(document).on("click", "#saveJobProfiles", function (e) {
  e.preventDefault();

  uniqueKeys = [];
  let isValid = true;
  const jobListings = [];

  // const companyId = 1;
  const companyId = CompanyProfileAddedId;
  const applicationStartDate = $("#applicationStartDate").val();
  const applicationEndDate = $("#applicationEndDate").val();
  const minCgpaRequired = parseFloat($("#minimumCGPAReq").val());
  const maxBacklogsAllowed = parseInt($("#maximumBacksAllowed").val());

  // Validating general form fields
  if (
    !applicationStartDate ||
    !applicationEndDate ||
    isNaN(minCgpaRequired) ||
    isNaN(maxBacklogsAllowed)
  ) {
    toastr.error(
      "Please fill out all required company details (dates, CGPA, backlogs)."
    );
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
    if (
      !jobProfile ||
      !jobDomain ||
      isNaN(minSalary) ||
      isNaN(maxSalary) ||
      !salaryUnit
    ) {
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
      SalaryUnit: salaryUnit,
    });
  });

  const JobProfileData = {
    companyId: parseInt(companyId),
    JobListings: jobListings,
  };

  if (!isValid) return;

  if (jobListings.length === 0) {
    toastr.warning("Please enter at least one valid job listing.");
    return;
  }

  if ($(this).attr("data-submittype") == "Add") {
    AddJobProfiles(JobProfileData);
  } else {
    UpdateJobProfiles(JobProfileData);
  }
});

$(document).on("click", "#updateCompanyProfile", function (e) {
  e.preventDefault();
  const companyId = $(this).attr("data-companyid");
  currentlyUpdatingCompanyId = companyId;
  toastr.error("this wokr")
  localStorage.setItem(
    "PartialViewFunctionName",
    `RenderUpdateCompanyProfileForm`
  );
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

  if (companyProfileForm.valid()) {
    UpdateCompanyProfileDetails(companyProfileFormData);
  }
});

$(document).on("click", "#updateCompanyJobListings", async function () {
  const companyIdToBeUpdated = parseInt($(this).attr("data-companyid"));
  window.location.hash = `edit-jobs-${companyIdToBeUpdated}`;
  // history.pushState({ view: 'updateCompanyJobListings', companyId: companyIdToBeUpdated },
  //   '', `/company/${companyIdToBeUpdated}/edit-job-listings`);
  CompanyProfileAddedId = companyIdToBeUpdated;
  RenderJobListingFormWithData(companyIdToBeUpdated);
});

async function RenderJobListingFormWithData(companyIdToBeUpdated) {
  RenderCompanyJobListingsForm();
  const data = await GetJobListingByCompanyData(companyIdToBeUpdated);
  await UpdateListingsFormWithData(data);
}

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
  $("#companyProfileFormRows").append(jobListingFormTemplate);
});

function RenderCompanyLists() {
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
  $.ajax({
    url: "/Company/RenderUpdateCompanyProfile",
    data: {
      CompanyId: companyId,
    },
    type: "GET",
    success: function (data) {
      $("#TPOMainContainer").html(data);
      toastr.error('asdlkf')
      console.log('asdlfjk')
    },
    error: function (xhr, status, error) {
      alert("An error occurred: " + error);
    },
  });
}

function RenderCompanyJobListingsForm() {
  toastr.success(`RenderCompanyJobListingsForm function called`)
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
  return new Promise((resolve, reject) => {
    $.ajax({
      url: "/Company/GetJobListings",
      type: "Post",
      data: { companyId: companyId },
      success: function (data) {
        resolve(data);
      },
      error: function (xhr, status, error) {
        reject(0);
      },
    });
  });
}

async function GetJobListingByCompanyData(companyId) {
  const jsonData = await GetJobListingsByCompany(companyId);
  return companyId == 0 ? null : jsonData.data;
}

async function UpdateListingsFormWithData(data) {
  const jobListings = data;
  let areJobListingsEmpty = $.isEmptyObject(jobListings)
  if (!areJobListingsEmpty) {
    $("#applicationEndDate").val(data[0].applicationEndDate);
    $("#applicationStartDate").val(data[0].applicationStartDate);
    $("#minimumCGPAReq").val(data[0].minCgpaRequired);
    $("#maximumBacksAllowed").val(data[0].maxBacklogsAllowed);


    jobListings.forEach((job, index) => {
      const rowHtml = `
    <div class="row row-cols-5 mb-3 job-profile-row" data-uniquekey="${job.uniqueGeneratedKey
        }"> 
      <div class="col-12 col-md mb-2 mb-md-0">
        <div class="form-floating mb-1">
          <select class="form-select" name="jobDomain">
            <option value="">Select Job Domain / Industry</option>
            <option value="IT" ${job.jobDomain === "IT" ? "selected" : ""
        }>Computer Science</option>
            <option value="ECE" ${job.jobDomain === "ECE" ? "selected" : ""
        }>Electronics and Comm.</option>
            <option value="MECH" ${job.jobDomain === "MECH" ? "selected" : ""
        }>Mechanical Engg.</option>
            <option value="ELECTRICAL" ${job.jobDomain === "ELECTRICAL" ? "selected" : ""
        }>Electrical Engg.</option>
            <option value="AUTOMOBILE" ${job.jobDomain === "AUTOMOBILE" ? "selected" : ""
        }>Automobile</option>
            <option value="PRINTING" ${job.jobDomain === "PRINTING" ? "selected" : ""
        }>Printing</option>
            <option value="CIVIL" ${job.jobDomain === "CIVIL" ? "selected" : ""
        }>Civil</option>
            <option value="TEXTILE" ${job.jobDomain === "TEXTILE" ? "selected" : ""
        }>Textile</option>
          </select>
          <label>Domain</label>
        </div>
      </div>

      <div class="col-12 col-md mb-2 mb-md-0">
        <div class="form-floating mb-1">
          <input type="text" class="form-control" name="jobProfile" value="${job.jobProfie
        }" />
          <label>Job Profile</label>
        </div>
      </div>

      <div class="col-12 col-md mb-2 mb-md-0">
        <div class="form-floating mb-1">
          <input type="text" class="form-control" name="minSalary" value="${job.minimumSalary
        }" />
          <label>Min. Salary</label>
        </div>
      </div>

      <div class="col-12 col-md mb-2 mb-md-0">
        <div class="form-floating mb-1">
          <input type="text" class="form-control" name="maxSalary" value="${job.maximumSalary
        }" />
          <label>Max. Salary</label>
        </div>
      </div>

      <div class="col-12 col-md mb-2 mb-md-0">
        <div class="form-floating mb-1">
          <input type="text" class="form-control" name="salaryUnit" value="${job.salaryUnit
        }" />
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
      $("#companyProfileFormRows").append(rowHtml);
    });
  }
  $("#saveJobProfiles").attr("data-submittype", "Update");
}
