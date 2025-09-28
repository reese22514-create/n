<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="UTF-8">
  <title>My Ultimate Website</title>
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <style>
    :root {
      --bg-color: #ffffff;
      --text-color: #000000;
      --accent-color: #0078D4;
    }
    body {
      margin: 0;
      font-family: 'Segoe UI', sans-serif;
      background-color: var(--bg-color);
      color: var(--text-color);
    }
    header {
      background: url('https://picsum.photos/1200/400') center/cover no-repeat;
      color: white;
      padding: 60px 20px;
      text-align: center;
    }
    nav {
      background-color: var(--accent-color);
      display: flex;
      justify-content: center;
      flex-wrap: wrap;
    }
    nav a {
      color: white;
      padding: 14px 20px;
      text-decoration: none;
    }
    nav a:hover {
      background-color: #005a9e;
    }
    .container {
      padding: 40px 20px;
      text-align: center;
    }
    iframe {
      width: 80%;
      height: 400px;
      border: none;
      margin: 20px 0;
    }
    .gallery {
      display: flex;
      flex-wrap: wrap;
      justify-content: center;
      gap: 10px;
    }
    .gallery img {
      width: 200px;
      height: 150px;
      object-fit: cover;
      border-radius: 8px;
    }
    form {
      margin-top: 40px;
    }
    input, textarea {
      width: 80%;
      padding: 10px;
      margin: 10px 0;
      border: 1px solid #ccc;
      border-radius: 5px;
    }
    button {
      padding: 10px 20px;
      background-color: var(--accent-color);
      color: white;
      border: none;
      border-radius: 5px;
      cursor: pointer;
    }
    button:hover {
      background-color: #005a9e;
    }
    footer {
      background-color: #202020;
      color: white;
      text-align: center;
      padding: 20px;
      margin-top: 40px;
    }
    .toggle-mode {
      position: fixed;
      top: 20px;
      right: 20px;
      background: var(--accent-color);
      color: white;
      border: none;
      padding: 10px;
      border-radius: 5px;
      cursor: pointer;
    }
    @media (max-width: 600px) {
      iframe {
        width: 100%;
        height: 250px;
      }
      .gallery img {
        width: 100px;
        height: 80px;
      }
    }
  </style>
</head>
<body>

  <button class="toggle-mode" onclick="toggleMode()">Toggle Mode</button>

  <header>
    <h1>Welcome to My Ultimate Website</h1>
    <p>Everything you need in one place</p>
  </header>

  <nav>
    <a href="#">Home</a>
    <a href="#">Videos</a>
    <a href="#">Gallery</a>
    <a href="#">Contact</a>
  </nav>

  <div class="container">
    <h2>Featured YouTube Video</h2>
    <iframe src="https://www.youtube.com/embed/dQw4w9WgXcQ" allowfullscreen></iframe>

    <h2>Image Gallery</h2>
    <div class="gallery">
      <img src="https://picsum.photos/200/150?random=1" alt="Gallery Image">
      <img src="https://picsum.photos/200/150?random=2" alt="Gallery Image">
      <img src="https://picsum.photos/200/150?random=3" alt="Gallery Image">
      <img src="https://picsum.photos/200/150?random=4" alt="Gallery Image">
    </div>

    <form>
      <h2>Contact Me</h2>
      <input type="text" placeholder="Your Name" required><br>
      <input type="email" placeholder="Your Email" required><br>
      <textarea rows="4" placeholder="Your Message"></textarea><br>
      <button type="submit">Send</button>
    </form>
  </div>

  <footer>
    <p>&copy; 2025 My Ultimate Website. All rights reserved.</p>
  </footer>

  <script>
    function toggleMode() {
      const root = document.documentElement;
      const isLight = getComputedStyle(root).getPropertyValue('--bg-color') === '#ffffff';
      root.style.setProperty('--bg-color', isLight ? '#1e1e1e' : '#ffffff');
      root.style.setProperty('--text-color', isLight ? '#f0f0f0' : '#000000');
    }
  </script>

</body>
</html>
