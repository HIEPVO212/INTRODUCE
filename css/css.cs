* css/style.css */
body {
    font-family: Arial, sans-serif;
    background: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%);
    display: flex;
    flex-direction: column;
    align-items: center;
    min-height: 100vh;
    margin: 0;
    padding: 20px;
}

h1 { color: white; text-shadow: 2px 2px 4px rgba(0,0,0,0.2); }

.container {
    display: flex;
    justify-content: center;
    gap: 20px;
    margin-top: 50px;
}

.card {
    background: white;
    border-radius: 15px;
    width: 200px;
    padding: 20px;
    text-align: center;
    box-shadow: 0 10px 20px rgba(0,0,0,0.1);
    transition: 0.3s;
    text-decoration: none; /* Bỏ gạch chân thẻ a */
    color: black;
}

.card:hover { transform: translateY(-10px); }

.card img {
    width: 100px;
    height: 100px;
    border-radius: 50%;
    object-fit: cover;
    margin-bottom: 15px;
}

.name { font-weight: bold; font-size: 1.2rem; }
.id { color: gray; font-size: 0.9rem; }