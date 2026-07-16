var cartItems = [];

function loadCart() {
    fetch('/Cart/GetCartAll?Usermaster_Id=' + userId)
        .then(res => res.json())
        .then(result => {
            var cartDiv = document.getElementById('cartItems');
            if (result.status == true) {
                var items = result.data;
                cartItems = items;
                var totalPrice = 0;
                var html = '';

                document.getElementById('totalItems').innerText = items.length;
                document.getElementById('summaryItems').innerText = items.length;

                items.forEach(function (item) {
                    var itemTotal = item.price * item.quantity;
                    totalPrice += itemTotal;

                    var stockVal = item.stock ? parseInt(item.stock) : 0;
                    var nameVal = (item.name || '').replace(/'/g, "\\'");

                    html += `
                        <div class="d-flex align-items-center mb-3 pb-3 border-bottom" id="item_${item.id}">
                            <img src="/assets/images/bel.jpg" class="cart-img me-3" />
                            <div class="flex-grow-1">
                                <div class="product-name">${item.name}</div>
                                <div class="product-price mt-1">₹${item.price}</div>
                                <div class="d-flex align-items-center mt-2">

                                    <button class="qty-btn"
                                        data-id="${item.id}"
                                        data-pid="${item.products_id}"
                                        data-uid="${item.usermaster_Id}"
                                        onclick="decreaseQty(this)">−</button>

                                    <span class="qty-count" id="qty_${item.id}">${item.quantity}</span>

                                    <button class="qty-btn"
                                        data-id="${item.id}"
                                        data-pid="${item.products_id}"
                                        data-uid="${item.usermaster_Id}"
                                        data-stock="${stockVal}"
                                        onclick="increaseQty(this)">+</button>

                                </div>
                            </div>
                            <button class="btn-remove ms-3" onclick="removeItem(${item.id})">
                                <i class="fa fa-trash"></i> Remove
                            </button>
                        </div>`;
                });

                cartDiv.innerHTML = html;
                document.getElementById('summaryPrice').innerText = totalPrice;
                document.getElementById('totalPrice').innerText = totalPrice;

                var allNames = items.map(i => i.name).join(', ');

                document.getElementById('btnPlaceOrder').href =
                    '/Order/Address?products_id=' + items[0].products_id +
                    '&TotalPayment=' + totalPrice +
                    '&ProductName=' + encodeURIComponent(allNames);

            } else {
                cartDiv.innerHTML = '<div class="text-center text-muted py-4"><i class="fa fa-shopping-cart fa-3x mb-3"></i><p>Cart is Empty!</p></div>';
                document.getElementById('btnPlaceOrder').href = '#';
            }
        });
}

// ✅ + Button — span se live quantity lo, stock se compare karo
function increaseQty(btn) {
    var id = btn.getAttribute('data-id');
    var products_id = btn.getAttribute('data-pid');
    var usermaster_Id = btn.getAttribute('data-uid');
    var stock = parseInt(btn.getAttribute('data-stock')) || 0;
    var currentQty = parseInt(document.getElementById('qty_' + id).innerText);

    if (currentQty >= stock) {
        alert('Sirf ' + stock + ' items available hain stock mein!');
        return;
    }

    var formData = new FormData();
    formData.append('Id', id);
    formData.append('products_id', products_id);
    formData.append('Usermaster_Id', usermaster_Id);
    formData.append('Quantity', currentQty + 1);
    formData.append('IsOrdered', false);

    fetch('/Cart/CartAddUpdate', { method: 'POST', body: formData })
        .then(() => loadCart());
}

// ✅ − Button — qty kam karo ya remove karo
function decreaseQty(btn) {
    var id = btn.getAttribute('data-id');
    var products_id = btn.getAttribute('data-pid');
    var usermaster_Id = btn.getAttribute('data-uid');
    var currentQty = parseInt(document.getElementById('qty_' + id).innerText);

    if (currentQty > 1) {
        var formData = new FormData();
        formData.append('Id', id);
        formData.append('products_id', products_id);
        formData.append('Usermaster_Id', usermaster_Id);
        formData.append('Quantity', currentQty - 1);
        formData.append('IsOrdered', false);

        fetch('/Cart/CartAddUpdate', { method: 'POST', body: formData })
            .then(() => loadCart());
    } else {
        removeItem(id);
    }
}

// ✅ Remove item
function removeItem(id) {
    fetch('/Cart/DeleteCart?Id=' + id)
        .then(() => loadCart());
}

// Page load hone pe cart load karo
loadCart();