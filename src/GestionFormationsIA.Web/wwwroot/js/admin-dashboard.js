(() => {
    if (typeof Chart === 'undefined') return;
    const read = id => {
        const node = document.getElementById(id);
        return node ? JSON.parse(node.textContent) : [];
    };
    const palette = ['#174A45', '#D36B4B', '#2F766D', '#A86619', '#6C817B', '#C79879'];
    const baseOptions = {
        responsive: true,
        maintainAspectRatio: false,
        plugins: { legend: { labels: { color: '#17211F', font: { family: 'system-ui' }, usePointStyle: true } } }
    };

    const categories = read('category-chart-data');
    const categoryCanvas = document.getElementById('categoryChart');
    if (categoryCanvas && categories.length) new Chart(categoryCanvas, {
        type: 'bar',
        data: { labels: categories.map(x => x.Label), datasets: [{ label: 'Formations', data: categories.map(x => x.Value), backgroundColor: '#174A45', borderRadius: 3 }] },
        options: { ...baseOptions, scales: { y: { beginAtZero: true, ticks: { precision: 0 }, grid: { color: '#E8DFD0' } }, x: { grid: { display: false } } } }
    });

    const enrollments = read('enrollment-chart-data');
    const enrollmentCanvas = document.getElementById('enrollmentChart');
    if (enrollmentCanvas && enrollments.length) new Chart(enrollmentCanvas, {
        type: 'doughnut',
        data: { labels: enrollments.map(x => x.Label), datasets: [{ data: enrollments.map(x => x.Value), backgroundColor: enrollments.map((_, i) => palette[i % palette.length]), borderColor: '#FFFFFF', borderWidth: 3 }] },
        options: { ...baseOptions, cutout: '64%' }
    });

    const monthly = read('monthly-chart-data');
    const monthlyCanvas = document.getElementById('monthlyChart');
    if (monthlyCanvas && monthly.length) new Chart(monthlyCanvas, {
        type: 'line',
        data: { labels: monthly.map(x => x.Label), datasets: [{ label: 'Inscriptions', data: monthly.map(x => x.Value), borderColor: '#D36B4B', backgroundColor: 'rgba(211,107,75,.12)', fill: true, tension: .28, pointBackgroundColor: '#174A45', pointRadius: 4 }] },
        options: { ...baseOptions, scales: { y: { beginAtZero: true, ticks: { precision: 0 }, grid: { color: '#E8DFD0' } }, x: { grid: { display: false } } } }
    });
})();
