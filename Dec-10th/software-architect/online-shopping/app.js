
async function loadProducts() {
    const container = document.getElementById("product-container");
    const status = document.getElementById("status");

    try {
        status.textContent = "Loading products...";

        const response = await fetch("https://dummyjson.com/products?limit=12");

        const data = await response.json();

        const products = data.products;

        container.innerHTML = "";

        products.forEach(product => {
            container.innerHTML += `
                <div class="card">
                    <img src="${product.thumbnail}" alt="${product.title}">

                    <h3>${product.title}</h3>

                    <p>${product.category}</p>

                    <p class="price">$${product.price}</p>

                    <p>Rating: ${product.rating}/5</p>

                    <p>Stock: ${product.stock}</p>
                </div>
            `;
        });

        status.textContent = `${products.length} products loaded`;

    } catch (error) {
        status.textContent = "Unable to load products. Please try again.";
        console.log(error);
    }
}
