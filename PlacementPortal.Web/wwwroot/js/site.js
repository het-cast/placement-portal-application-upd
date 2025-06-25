// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.
GetNotificationsData();
const connection = new signalR.HubConnectionBuilder()
    .withUrl("/notificationHub")
    .build();

connection.on("ReceiveNotification", function (message, id) {
    console.log("Message received");
    console.log(`Message : ${message}`);
    console.log(`ID allocated with that : ${id}`);

    toastr.success("Notifications Received", 'success', { timeOut: 10000 });
    GetNotificationsData();
});

connection.start().catch(function (err) {
    console.error(err.toString());
});

connection.onclose(() => {
    console.warn("SignalR connection closed");
});

connection.onreconnecting(error => {
    console.warn("Reconnecting to SignalR:", error);
});

connection.onreconnected(() => {
    console.log("SignalR reconnected");
});

function GetNotificationsData() {
    $.ajax({
        url: "/Notification/GetUnreadNotificationsCountForCurrentUser",
        type: "GET",
        data: {
        },
        success: function (data) {
            console.log(data)
            console.log(data.data.length);
            const notificationsContainerUl = $(".notifications-dropdown-menu");
            const notificationsArray = data.data;
            const unreadNotificationsCount = data.data.length;
            let liElements = `<li id="readAllNotificationBtn" class="w-100 d-flex justify-content-end">
                                <span class="dropdown-item btn me-3" style="color: #764ba2; border: 1px solid #764ba2; width:40%;">Read All
                                </span>
                              </li>
                              <li>
                                <hr class="dropdown-divider">
                              </li>
                              `;
            if (unreadNotificationsCount <= 0) {
                const noNotificationHtml = `
                    <li>
                        <span class="dropdown-item"> No Notifications there to be shown
                        </span>
                    </li>
                `
                notificationsContainerUl.html(noNotificationHtml);
            }
            if (unreadNotificationsCount > 0) {
                $("#notificationsCount").html(unreadNotificationsCount);
                notificationsArray.forEach(notification => {
                    liElements += `
                        <li class="">
                            <div class="d-flex flex-wrap text-wrap">
                                <span class="dropdown-item text-wrap">${notification.message}
                                </span>
                                <button id="readSingularNotificationBtn" data-notificationMapId="${notification.id}" class="w-75 d-flex justify-content-center" style="color: #764ba2; border: 1px solid #764ba2;">
                                    Read
                              </button>
                            </div> 
                        </li>
                        <li>
                            <hr class="dropdown-divider">
                        </li>
                    `
                });
                notificationsContainerUl.html(liElements);
            }
        },
        error: function (xhr, status, error) {

        },
    });
}

$(document).on("click", "#readAllNotificationBtn", function (e) {
    e.preventDefault();
    MarkReadAllNotifications();
})

$(document).on("click", "#readSingularNotification", function(e) {
    e.preventDefault();
    e.stopPropagation();
})

function MarkReadAllNotifications() {
    $.ajax({
        url: "/Notification/ReadAllNotificationsOfCurrentUser",
        type: "POST",
        success: function (response) {
            if (response.success) {
                toastr.success(response.message);
                GetNotificationsData();
            }
            else {
                toastr.error(response.message);
            }
        },
        error: function (xhr, status, error) {

        },
    });
}