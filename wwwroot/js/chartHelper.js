export function createChart(canvasId, type, data, options) {
    const ctx = document.getElementById(canvasId);
    if (!ctx) return null;
    
    return new Chart(ctx, {
        type: type,
        data: data,
        options: options
    });
}

export function destroyChart(chart) {
    if (chart) {
        chart.destroy();
    }
}
