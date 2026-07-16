var Userdatatable = function () {
    // showLoader();
    // Private functions

    // demo initializer
    return {
        UserJSONArray: [],

        init: function () {
            this.fetchData();
        },

        fetchData: async function () {
            try {
                const response = await fetch('/User/GetAll');
                if (!response.ok) {
                    throw new Error('Network response was not ok');
                }

                const ResponseData = await response.json();

                console.log(ResponseData.data);

                this.UserJSONArray = ResponseData.data;

                // Initialize the datatable
                this.initializeDatatable();
            } catch (error) {
                console.error('Fetch error:', error);
            }
        },

        initializeDatatable: function () {
            var datatable = $('#User_datatable').KTDatatable({
                // datasource definition
                data: {
                    type: 'local',
                    source: this.UserJSONArray,
                    pageSize: 10,
                },

                // layout definition
                layout: {
                    scroll: false, // enable/disable datatable scroll both horizontal and vertical when needed.
                    // height: 450, // datatable's body's fixed height
                    footer: false, // display/hide footer
                },

                // column sorting
                sortable: true,

                pagination: true,

                search: {
                    input: $('#kt_datatable_search_query'),
                    key: 'generalSearch'
                },

                // columns definition
                columns: [{
                    field: 'id',
                    title: 'ID',
                    sortable: false,
                    visible: false,
                    width: 20,
                    type: 'number',
                    selector: {
                        class: ''
                    },
                    textAlign: 'center',
                }, {
                    field: 'SerialNo',
                    title: 'S.No.',
                    width: 50,
                    template: function (row, index) {
                        return ++index;
                    }
                }, {
                    field: 'name',
                    title: 'Name',
                }, {
                    field: 'email',
                    title: 'Email',
                }, {
                    field: 'address',
                    title: 'Address',
                }, {
                    field: 'isActive',
                    title: 'Status',
                    // Callback function for column rendering
                    template: function (row) {
                        var status = {
                            1: {
                                'title': 'Active',
                                'class': 'label-light-success'
                            },
                            0: {
                                'title': 'Inactive',
                                'class': 'label-light-danger'
                            },
                        };

                        // Use row.IsActive to access the correct status
                        var currentStatus = status[row.isActive];

                        // Handle cases where IsActive does not match any status (fallback)
                        if (!currentStatus) {
                            return '<span class="label font-weight-bold label-lg label-light-warning label-inline">Unknown</span>';
                        }

                        return '<span class="label font-weight-bold label-lg ' +
                            currentStatus.class +
                            ' label-inline">' +
                            currentStatus.title +
                            '</span>';
                    },
                }, {
                    field: 'mobileNo',
                    title: 'Mobile No',
                },
                {
                    field: 'createdDate',
                    title: 'Created Date ',
                },

                {
                    field: 'action',
                    title: 'Edit Delete Toggle',
                    sortable: false,
                    width: 190,
                    overflow: 'visible',
                    autoHide: false,
                    template: function (row) {
                        return '\
							<a href="javascript:;" class="btn btn-sm btn-clean btn-icon mr-2" title="Edit details" data-id="' + row.id + '" onclick = "UserEdit(this)">\
	                            <span class="svg-icon svg-icon-md">\
	                                <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="24px" height="24px" viewBox="0 0 24 24" version="1.1">\
	                                    <g stroke="none" stroke-width="1" fill="none" fill-rule="evenodd">\
	                                        <rect x="0" y="0" width="24" height="24"/>\
	                                        <path d="M8,17.9148182 L8,5.96685884 C8,5.56391781 8.16211443,5.17792052 8.44982609,4.89581508 L10.965708,2.42895648 C11.5426798,1.86322723 12.4640974,1.85620921 13.0496196,2.41308426 L15.5337377,4.77566479 C15.8314604,5.0588212 16,5.45170806 16,5.86258077 L16,17.9148182 C16,18.7432453 15.3284271,19.4148182 14.5,19.4148182 L9.5,19.4148182 C8.67157288,19.4148182 8,18.7432453 8,17.9148182 Z" fill="#000000" fill-rule="nonzero"\ transform="translate(12.000000, 10.707409) rotate(-135.000000) translate(-12.000000, -10.707409) "/>\
	                                        <rect fill="#000000" opacity="0.3" x="5" y="20" width="15" height="2" rx="1"/>\
	                                    </g>\
	                                </svg>\
	                            </span>\
							</a>\
							<a href="javascript:;" class="btn btn-sm btn-clean btn-icon" title="Delete" data-id="' + row.id + '" onclick = "UserDelete(this)">\
	                            <span class="svg-icon svg-icon-md">\
	                                <svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="24px" height="24px" viewBox="0 0 24 24" version="1.1">\
	                                    <g stroke="none" stroke-width="1" fill="none" fill-rule="evenodd">\
	                                        <rect x="0" y="0" width="24" height="24"/>\
	                                        <path d="M6,8 L6,20.5 C6,21.3284271 6.67157288,22 7.5,22 L16.5,22 C17.3284271,22 18,21.3284271 18,20.5 L18,8 L6,8 Z" fill="#000000" fill-rule="nonzero"/>\
	                                        <path d="M14,4.5 L14,4 C14,3.44771525 13.5522847,3 13,3 L11,3 C10.4477153,3 10,3.44771525 10,4 L10,4.5 L5.5,4.5 C5.22385763,4.5 5,4.72385763 5,5 L5,5.5 C5,5.77614237 5.22385763,6 5.5,6 L18.5,6 C18.7761424,6 19,5.77614237 19,5.5 L19,5 C19,4.72385763 18.7761424,4.5 18.5,4.5 L14,4.5 Z" fill="#000000" opacity="0.3"/>\
	                                    </g>\
	                                </svg>\
	                            </span>\
							</a>\
                               <a href="javascript:;" class="btn btn-sm btn-clean btn-icon mr-2" title="Toggle Status" data-id="' + row.id + '" onclick="UserToggle(this)">\
	                           <svg xmlns="http://www.w3.org/2000/svg" width="24px" height="24px" viewBox="0 0 24 24">\
                                 <rect x="1" y="7" width="22" height="10" rx="5" fill="' + (row.isActive == 1 ? '#00b69b' : '#ccc') + '"/>\
                                    <circle cx="' + (row.isActive == 1 ? '17' : '7') + '" cy="12" r="5" fill="white"/>\
                              </svg>\
							</a>\
						';
                    },
                }],
            });
        }

    };
    // hideLoader();
}();

jQuery(document).ready(function () {
    Userdatatable.init();
});


function UserEdit(element) {
    console.log("Edit clicked");

    const UserId = element.getAttribute("data-id");
    console.log("UserId:", UserId);

    if (!UserId) {
        console.error("User ID is missing.");
        return;
    }

    $.ajax({
        url: "/User/GetUserById",
        type: "GET",
        data: { Id: UserId },
        success: function (response) {
            console.log("Full response:", response);

            let data = response.data ? response.data : response;

            if (Array.isArray(data)) {
                data = data[0];
            }

            if (data) {
                
                document.getElementById("Id").value = data.id || "";
                document.getElementById("UserName").value = data.name || "";
                document.getElementById("UserEmail").value = data.email || "";
                document.getElementById("UserPassword").value = data.password || "";
                document.getElementById("UserMobileNo").value = data.mobileNo || "";
                document.getElementById("UserAddress").value = data.address || "";
                document.getElementById("UserRoleID").value = data.roleID || "";

                document.querySelector("#newRecordModal .modal-title").innerText = "Edit Record";

                $("#newRecordModal").modal("show");

            } else {
                console.warn("No data found.");
            }
        },
        error: function (xhr, status, error) {
            console.error("AJAX Error:", status, error);
        },
    });
}

function UserDelete(element) {
    const UserId = element.dataset.id;

    if (!UserId) {
        console.error(" User ID is missing.");
        return;
    }

    $.ajax({
        url: "/User/DeleteUser",
        type: "GET",
        data: { Id: UserId },
        success: function (response) {
            location.reload();
        },
        error: function (xhr, status, error) {
            console.error(`AJAX Error: ${status} | ${error}`);
        },
    });
}

function UserToggle(element) {
    const UserId = element.dataset.id;

    if (!UserId) {
        console.error("User ID is missing.");
        return;
    }

    $.ajax({
        url: "/User/ToggleUser",
        type: "GET",
        data: { Id: UserId },
        success: function (response) {
            location.reload();
        },
        error: function (xhr, status, error) {
            console.error(`AJAX Error: ${status} | ${error}`);
        },
    });
}