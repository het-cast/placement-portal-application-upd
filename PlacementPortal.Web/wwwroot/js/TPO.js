console.log("Training and Placement Officer Javascript is working");
const jobListingRowsContainer = $("#companyProfileFormRows");
const jobListingFormTemplate = `
<div class="row row-cols-5 mb-3 job-profile-row">
                    <div class="col-12 col-md mb-2 mb-md-0">
                        <div class="form-floating mb-1">
                            <input type="text" class="form-control" id="enrollmentNumber"
                                placeholder="Enrollment Number : ">
                            <label for="enrollmentNumber">Job Profile</label>
                            <span class="text-danger"></span>
                        </div>
                    </div>
                    <div class="col-12 col-md mb-2 mb-md-0">
                        <div class="form-floating mb-1">
                            <input type="text" class="form-control" id="enrollmentNumber"
                                placeholder="Enrollment Number : ">
                            <label for="enrollmentNumber">Job Domain</label>
                            <span class="text-danger"></span>
                        </div>
                    </div>
                    <div class="col-12 col-md mb-2 mb-md-0">
                        <div class="form-floating mb-1">
                            <input type="text" class="form-control" id="enrollmentNumber"
                                placeholder="Enrollment Number : ">
                            <label for="enrollmentNumber">Min. Salary</label>
                            <span class="text-danger"></span>
                        </div>
                    </div>
                    <div class="col-12 col-md mb-2 mb-md-0">
                        <div class="form-floating mb-1">
                            <input type="text" class="form-control" id="enrollmentNumber"
                                placeholder="Enrollment Number : ">
                            <label for="enrollmentNumber">Max. Salary</label>
                            <span class="text-danger"></span>
                        </div>
                    </div>
                    <div class="col-12 col-md mb-2 mb-md-0">
                        <div class="form-floating mb-1">
                            <input type="text" class="form-control" id="enrollmentNumber"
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
`

$(document).ready(function () {
    // RenderCompanyJobListingsForm();
})

$(document).on('click', ".delete-job-profile", function(){
    console.log("You have clicked on delete icon");
    $(this).closest(".job-profile-row").remove();
})

$(document).on('click', "#companyProfileFormNavigation", function () {
    console.log("form shjould oopen")
    RenderCompanyProfileForm();
})

$(document).on('click', "#SaveCompanyAndNavigateJob", function (e) {
    e.preventDefault();
    RenderCompanyJobListingsForm();
})

$(document).on('click', "#addNewJobListing", function () {
    console.log(`New Job Listing has to be added`);
    $("#companyProfileFormRows").append(jobListingFormTemplate)
    // jobListingRowsContainer.append(jobListingFormTemplate);
    console.log(`Template should have to be added till now`)
})

function RenderCompanyProfileForm() {
    console.log("ewr")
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

