document.addEventListener("DOMContentLoaded", () => {
    const container = document.getElementById("news-container");
    const loader = document.getElementById("loader");
    const sentinel = document.getElementById("sentinel");

    let skip = container.querySelectorAll(".news-card").length;
    const take = parseInt(container.dataset.take, 6);
    let isLoading = false;
    let hasMore = true;

    async function loadMoreNews() {
        if (isLoading || !hasMore) return;
        isLoading = true;
        loader.classList.remove("d-none");

        try {
            const response = await fetch(`/News/LoadMore?skip=${skip}&take=${take}`);
            if (response.ok) {
                const html = await response.text();

                if (html.trim() === "") {
                    // Больше новостей нет → отключаем sentinel
                    hasMore = false;
                    observer.unobserve(sentinel);
                    sentinel.remove(); // убираем из DOM
                } else {
                    container.insertAdjacentHTML("beforeend", html);
                    skip = container.querySelectorAll(".news-card").length;
                }
            } else {
                console.error("Ошибка сервера:", response.status);
            }
        } catch (err) {
            console.error("Ошибка загрузки:", err);
        } finally {
            loader.classList.add("d-none");
            isLoading = false;
        }
    }

    // Наблюдатель
    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                loadMoreNews();
            }
        });
    }, {
        rootMargin: "150px", // подгружаем немного заранее
    });

    observer.observe(sentinel);
});