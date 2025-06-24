// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.
const connection = new signalR.HubConnectionBuilder()
    .withUrl("/notificationHub")
    .build();

connection.on("ReceiveNotification", function (message, id) {
    console.log("Message received");
    console.log(`Message : ${message}`);
    console.log(`ID allocated with that : ${id}`);

    toastr.success("Notifications Received",'success',{timeOut:10000});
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
