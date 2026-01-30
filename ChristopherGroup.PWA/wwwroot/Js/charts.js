window.ChartManager = {
    charts: {},

    createBarChart: function (canvasId, labels, dataValues) {
        const ctx = document.getElementById(canvasId);

        if (this.charts[canvasId]) this.charts[canvasId].destroy();

        this.charts[canvasId] = new Chart(ctx, {
            type: 'bar',
            data: {
                labels: labels,
                datasets: [{
                    label: "",
                    data: dataValues,
                    borderRadius: 10,
                    backgroundColor: '#004A8F'
                }]
            },
            options: {
                indexAxis: 'y',
                responsive: true,
                plugins: {
                    legend: { display: false }
                },
                scales: {
                    x: {
                        beginAtZero: true,
                        grid: {
                            display: false
                        }
                    },
                    y: {
                        grid: {
                            display: false
                        }
                    }
                }
            }
        });
    },

    createDonutChart: function (canvasId, values, colors, total) {
        const ctx = document.getElementById(canvasId);

        if (this.charts[canvasId]) this.charts[canvasId].destroy();

        this.charts[canvasId] = new Chart(ctx, {
            type: 'doughnut',
            data: {
                labels: ["3 months", "5 months", "10 months", "14 months"],
                datasets: [{
                    data: values,
                    backgroundColor: colors,
                    borderWidth: 2
                }]
            },
            options: {
                responsive: true,
                cutout: "90%",
                plugins: {
                    legend: { position: 'bottom' },
                    datalabels: {
                        display: false
                    }
                }
            },
            //plugins: [{
            //    id: "centerText",
            //    afterDraw(chart) {
            //        const { ctx } = chart;
            //        ctx.save();
            //        ctx.font = "bold 22px Arial";
            //        ctx.fillStyle = "#333";
            //        ctx.textAlign = "center";
            //        ctx.textbaseline = "middle";
            //        ctx.fillText("Grand", chart.width / 2, chart.height / 2 - 10);
            //        ctx.fillText("Total", chart.width / 2, chart.height / 2 + 15);

            //        ctx.font = "bold 24px Arial";
            //        ctx.fillText("R" + total, chart.width / 2, chart.height / 2 + 50);
            //        ctx.restore();
            //    }
            //}]
            plugins: [{
                id: "centerText",
                afterDraw(chart) {
                    const { ctx } = chart;
                    const meta = chart.getDatasetMeta(0);
                    const centerX = meta.data[0].x;
                    const centerY = meta.data[0].y;

                    ctx.save();
                    ctx.font = "bold 22px Arial";
                    ctx.fillStyle = "#333";
                    ctx.textAlign = "center";
                    ctx.textBaseline = "middle"; // important for vertical centering

                    ctx.fillText("Grand", centerX, centerY - 20);
                    ctx.fillText("Total", centerX, centerY + 5);

                    ctx.font = "bold 24px Arial";
                    ctx.fillText("R1" + total, centerX, centerY + 35);
                    ctx.restore();
                }
            }]
        });
    },

    createLegalStatusStacked: function (canvasId, labels, greenValues, greyValues, redValues, yellowValues) {
        const ctx = document.getElementById(canvasId);

        if (this.charts[canvasId]) this.charts[canvasId].destroy();

        this.charts[canvasId] = new Chart(ctx, {
            type: "bar",
            data: {
                labels: labels,
                datasets: [
                    { label: "Green", backgroundColor: "#1DB954", data: greenValues, stack: "stack1", barThickness: 50, borderRadius: 6 },
                    { label: "Grey", backgroundColor: "#d9d9d9", data: greyValues, stack: "stack1", barThickness: 50, borderRadius: 6 },
                    { label: "Red", backgroundColor: "#b22222", data: redValues, stack: "stack1", barThickness: 50, borderRadius: 6 },
                    { label: "Yellow", backgroundColor: "#ffcc00", data: yellowValues, stack: "stack1", barThickness: 50, borderRadius: 6 }
                ]
            },
            //options: {
            //    responsive: true,
            //    plugins: { legend: { display: false } },
            //    scales: {
            //        x: { stacked: true },
            //        y: { stacked: true }
            //    }
            //}
            options: {
                responsive: true,
                plugins: {
                    legend: { display: false },
                    title: { display: false }
                },
                scales: {
                    x: {
                        stacked: true,
                        ticks: {
                            autoSkip: false,
                            maxRotation: 90,
                            minRotation: 90,
                            font: { size: 12 }
                        },
                        grid: {
                            display: false
                        }
                    },
                    y: {
                        stacked: true,
                        beginAtZero: true,
                        grid: {
                            display: false
                        }
                    }
                }
            }
        });
    },
    createDonutChartO: function (canvasId, values, colors) {
        const ctx = document.getElementById(canvasId);

        if (this.charts[canvasId]) this.charts[canvasId].destroy();

        this.charts[canvasId] = new Chart(ctx, {
            type: 'doughnut',
            data: {
                datasets: [{
                    data: values,
                    backgroundColor: colors,
                    borderWidth: 2
                }]
            },
            options: {
                responsive: true,
                cutout: "90%",
                plugins: {
                    /*legend: { position: 'bottom' },*/
                    datalabels: {
                        display: false
                    }
                }
            },
            plugins: [{
                id: "centerText",
                afterDraw(chart) {
                    const { ctx } = chart;
                    const meta = chart.getDatasetMeta(0);
                    const centerX = meta.data[0].x;
                    const centerY = meta.data[0].y;

                    ctx.save();
                    ctx.textAlign = "center";
                    ctx.textBaseline = "middle"; // vertical centering
                    ctx.font = "16px Arial";
                    ctx.fillStyle = "#333";
                    ctx.fillText("Facility Available", centerX, centerY - 30);
                    ctx.font = "bold 20px Arial";
                    ctx.fillStyle = "green";
                    ctx.fillText("R2 000 000.00", centerX, centerY - 5);
                    ctx.font = "16px Arial";
                    ctx.fillStyle = "#333";
                    ctx.fillText("Facility Used", centerX, centerY + 25);
                    ctx.font = "16px Arial";
                    ctx.fillStyle = "#333";
                    ctx.fillText("R3 000 000.00", centerX, centerY + 50);

                    ctx.restore();
                }
            }]
        });
    },
};

function showToast() {
    $('#ErrorToast').toast('show');
}