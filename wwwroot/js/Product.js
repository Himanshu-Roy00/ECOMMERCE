var Productdatatable = function () {
    return {
        ProductJSONArray: [],

        init: function () {
            this.fetchData();
        },

        fetchData: async function () {
            try {
                const response = await fetch('/Product/GetAll');
                if (!response.ok) {
                    throw new Error('Network response was not ok');
                }

                const ResponseData = await response.json();
                console.log(ResponseData.data);
                this.ProductJSONArray = ResponseData.data;
                this.initializeDatatable();
            } catch (error) {
                console.error('Fetch error:', error);
            }
        },

        initializeDatatable: function () {
            var datatable = $('#Product_datatable').KTDatatable({
                data: {
                    type: 'local',
                    source: this.ProductJSONArray,
                    pageSize: 10,
                },

                layout: {
                    scroll: false,
                    footer: false,
                },

                sortable: true,
                pagination: true,

                search: {
                    input: $('#Warehouse_DataTable_search_query'),
                    key: 'generalSearch'
                },

                columns: [{
                    field: 'id',
                    title: 'ID',
                    sortable: false,
                    visible: false,
                    width: 20,
                    type: 'number',
                    selector: { class: '' },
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
                    field: 'createdDate',
                    title: 'Created Date',
                }, {
                    field: 'updatedDate',
                    title: 'Updated Date',
                }, {
                    field: 'uom',
                    title: 'UOM',
                }, {
                    field: 'category',
                    title: 'Category',
                }, {
                    field: 'brand',
                    title: 'Brand',
                }, {
                    field: 'isActive',
                    title: 'Status',
                    template: function (row) {
                        var status = {
                            1: { 'title': 'Active', 'class': 'label-light-success' },
                            0: { 'title': 'Inactive', 'class': 'label-light-danger' },
                        };

                        var currentStatus = status[row.isActive];

                        if (!currentStatus) {
                            return '<span class="label font-weight-bold label-lg label-light-warning label-inline">Unknown</span>';
                        }

                        return '<span class="label font-weight-bold label-lg ' +
                            currentStatus.class + ' label-inline">' +
                            currentStatus.title + '</span>';
                    },
                }, {
                    field: 'description',
                    title: 'Description',
                }, {
                    field: 'action',
                    title: 'Edit Delete Toggle',
                    sortable: false,
                    width: 190,
                    overflow: 'visible',
                    autoHide: false,
                    template: function (row) {
                        return '\
                            <a href="javascript:;" class="btn btn-sm btn-clean btn-icon mr-2" title="Edit details" data-id="' + row.id + '" onclick="ProductEdit(this)">\
                                <span class="svg-icon svg-icon-md">\
                                    <svg xmlns="http://www.w3.org/2000/svg" width="24px" height="24px" viewBox="0 0 24 24" version="1.1">\
                                        <g stroke="none" stroke-width="1" fill="none" fill-rule="evenodd">\
                                            <rect x="0" y="0" width="24" height="24"/>\
                                            <path d="M8,17.9148182 L8,5.96685884 C8,5.56391781 8.16211443,5.17792052 8.44982609,4.89581508 L10.965708,2.42895648 C11.5426798,1.86322723 12.4640974,1.85620921 13.0496196,2.41308426 L15.5337377,4.77566479 C15.8314604,5.0588212 16,5.45170806 16,5.86258077 L16,17.9148182 C16,18.7432453 15.3284271,19.4148182 14.5,19.4148182 L9.5,19.4148182 C8.67157288,19.4148182 8,18.7432453 8,17.9148182 Z" fill="#000000" fill-rule="nonzero" transform="translate(12.000000, 10.707409) rotate(-135.000000) translate(-12.000000, -10.707409)"/>\
                                            <rect fill="#000000" opacity="0.3" x="5" y="20" width="15" height="2" rx="1"/>\
                                        </g>\
                                    </svg>\
                                </span>\
                            </a>\
                            <a href="javascript:;" class="btn btn-sm btn-clean btn-icon" title="Delete" data-id="' + row.id + '" onclick="ProductDelete(this)">\
                                <span class="svg-icon svg-icon-md">\
                                    <svg xmlns="http://www.w3.org/2000/svg" width="24px" height="24px" viewBox="0 0 24 24" version="1.1">\
                                        <g stroke="none" stroke-width="1" fill="none" fill-rule="evenodd">\
                                            <rect x="0" y="0" width="24" height="24"/>\
                                            <path d="M6,8 L6,20.5 C6,21.3284271 6.67157288,22 7.5,22 L16.5,22 C17.3284271,22 18,21.3284271 18,20.5 L18,8 L6,8 Z" fill="#000000" fill-rule="nonzero"/>\
                                            <path d="M14,4.5 L14,4 C14,3.44771525 13.5522847,3 13,3 L11,3 C10.4477153,3 10,3.44771525 10,4 L10,4.5 L5.5,4.5 C5.22385763,4.5 5,4.72385763 5,5 L5,5.5 C5,5.77614237 5.22385763,6 5.5,6 L18.5,6 C18.7761424,6 19,5.77614237 19,5.5 L19,5 C19,4.72385763 18.7761424,4.5 18.5,4.5 L14,4.5 Z" fill="#000000" opacity="0.3"/>\
                                        </g>\
                                    </svg>\
                                </span>\
                            </a>\
                               <a href="javascript:;" class="btn btn-sm btn-clean btn-icon mr-2" title="Toggle Status" data-id="' + row.id + '" onclick="ProductToggle(this)">\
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
}();

jQuery(document).ready(function () {
    Productdatatable.init();
});


function ProductEdit(element) {
    const ProductId = element.dataset.id;

    if (!ProductId) {
        console.error("Product ID is missing.");
        return;
    }

    $.ajax({
        url: "/Product/GetProductById",
        type: "GET",
        data: { Id: ProductId },
        success: function (response) {
            console.log("Full response:", response);

            if (response.data.length > 0) {
                const data = response.data[0];

                document.getElementById("ProductName").value = data.name;
                document.getElementById("ProductDescription").value = data.description;  
                document.getElementById("pid").value = data.id;
                document.getElementById("ProductQuantity").value = data.quantity;
                document.getElementById("ProductPrice").value = data.price;
                document.getElementById("ProductTax").value = data.taxes;
                document.getElementById("ProductSize").value = data.size;
                document.getElementById("ProductTag").value = data.tag;
                document.getElementById("CategoryDropdown").value = data.category;
                document.getElementById("BrandDropdown").value = data.brand;
                document.getElementById("UOMDropdown").value = data.uom;


                const myModal = new bootstrap.Modal(document.getElementById("ProductModalSizeLg"));
                myModal.show();
            } else {
                console.warn("No data found for the given Product ID.");
            }
        },
        error: function (xhr, status, error) {
            console.error(`AJAX Error: ${status} | ${error}`);
        },
    });
}


function ProductDelete(element) {
    const ProductId = element.dataset.id;

    if (!ProductId) {
        console.error("Product ID is missing.");
        return;
    }

    $.ajax({
        url: "/Product/DeleteProduct",
        type: "GET",
        data: { Id: ProductId },
        success: function (response) {
            location.reload();
        },
        error: function (xhr, status, error) {
            console.error(`AJAX Error: ${status} | ${error}`);
        },
    });
}

function ProductToggle(element) {
    const ProductId = element.dataset.id;

    if (!ProductId) {
        console.error("Product ID is missing.");
        return;
    }

    $.ajax({
        url: "/Product/ToggleProduct",
        type: "GET",
        data: { Id: ProductId },
        success: function (response) {
            location.reload();
        },
        error: function (xhr, status, error) {
            console.error(`AJAX Error: ${status} | ${error}`);
        },
    });
}