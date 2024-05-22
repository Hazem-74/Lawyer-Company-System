using ChartExample.Models.Chart;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using DashCompany.Models;
using DashCompany.Models.Shared;
using DashCompany.Models.JsChart;
using System.Text.Json;

namespace DashCompany.Pages.InsideCompany.Statistics
{
    public class StatisticsModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string Lname { get; set; }
        public ChartJs BarChart { get; set; }
        public string ChartJson { get; set; }
        public List<string> ChartJsons { get; set; }

        private readonly DB db;

        public StatisticsModel(DB db)
        {
            BarChart = new ChartJs();
            ChartJsons = new List<string>();
            this.db = db;
        }
        public static List<string> Descriptions = new List<string>()
        {
            "This chart shows the distribution of clients based on their demographics.",
            "This chart shows the top revenue generating clients over a specific period.",
            "This chart shows the top performing services based on income generated.",
            "This chart shows the distribution of service requests across different time periods.",
            "This chart shows the trends in monthly service requests over a specific period.",
            "This chart shows the total number of requests received for each service.",
            "This chart shows the total number of service days used for each service.",
            "This chart shows the contribution of each service to the total income generated.",
            "This chart shows the distribution of service durations (in days) for completed services.",
            "This chart shows the average salary of each employee.",
            "This chart shows the top performing lawyers based on the number of tasks completed.",
            "This chart shows the trend in monthly revenue over a specific period.",
            "This chart shows the average transaction amount per client.",
            "This chart shows the approval rate for bills sent to clients.",
            "This chart shows the distribution of bills based on their current status (pending, approved, rejected).",
        };
        public void OnGet()
        {
            // Call the methods to fetch data and set up the charts
            SetClientDemographicsChart();
            SetTopRevenueGeneratingClientsChart();
            SetTopPerformingServicesChart();
            SetServiceRequestDistributionChart();
            SetMonthlyServiceRequestTrendsChart();
            SetTotalRequestsPerServiceChart();
            SetTotalServiceDaysPerServiceChart();
            SetServiceIncomeContributionChart();
            SetServiceDurationAnalysisChart();
            SetSalaryChart();
            SetTopPerformingLawyersChart();
            SetMonthlyRevenueTrendChart();
            SetAverageTransactionAmountPerClientChart();
            SetBillApprovalRateChart();
            SetBillStatusAnalysisChart();
        }

        private void SetUpBarChart(Dictionary<string, int> dataToDisplay, string label, string yAxisLabel)
        {
            try
            {
                BarChart.type = "bar";

                var labelsArray = new List<string>();
                var dataArray = new List<double>();
                foreach (var data in dataToDisplay)
                {
                    labelsArray.Add(data.Key);
                    dataArray.Add(data.Value);
                }
                BarChart.data.labels = labelsArray;

                var firstDataset = new Dataset
                {
                    label = label,
                    data = dataArray.ToArray(),
                    backgroundColor = ["rgba(54, 162, 235, 0.5)", "rgba(255, 99, 132, 0.5)", "rgba(75, 192, 192, 0.5)", "rgba(255, 206, 86, 0.5)", "rgba(153, 102, 255, 0.5)"],
                    borderColor = ["rgba(75, 192, 192, 1)", "rgba(255, 99, 132, 1)", "rgba(75, 192, 192, 1)", "rgba(255, 206, 86, 1)", "rgba(153, 102, 255, 1)"],
                    borderWidth = 1
                };

                BarChart.data.datasets = new List<Dataset> { firstDataset };

                ChartJson = JsonConvert.SerializeObject(BarChart, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
                // Add options to increase the chart size
                
                BarChart.options = new Options
                {
                    responsive = true,
                   
                };
                // Serialize the BarChart object to JSON using System.Text.Json
                var options = new System.Text.Json.JsonSerializerOptions
                {
                    WriteIndented = true,
                    IgnoreNullValues = true
                };
                ChartJson = System.Text.Json.JsonSerializer.Serialize(BarChart, options);
                ChartJsons.Add(ChartJson);
            }
            catch (Exception e)
            {
                Console.WriteLine("Error initializing the bar chart inside Statistics.cshtml.cs: " + e.Message);
                throw e;
            }
        }

        private void SetUpLineChart(Dictionary<string, int> dataToDisplay, string label, string yAxisLabel)
        {
            try
            {
                BarChart.type = "line";

                var labelsArray = new List<string>();
                var dataArray = new List<double>();
                foreach (var data in dataToDisplay)
                {
                    labelsArray.Add(data.Key);
                    dataArray.Add(data.Value);
                }
                BarChart.data.labels = labelsArray;

                var firstDataset = new Dataset
                {
                    label = label,
                    data = dataArray.ToArray(),
                    backgroundColor = ["rgba(54, 162, 235, 0.5)", "rgba(255, 99, 132, 0.5)", "rgba(75, 192, 192, 0.5)", "rgba(255, 206, 86, 0.5)", "rgba(153, 102, 255, 0.5)"],
                    borderColor = ["rgba(75, 192, 192, 1)", "rgba(255, 99, 132, 1)", "rgba(75, 192, 192, 1)", "rgba(255, 206, 86, 1)", "rgba(153, 102, 255, 1)"],
                    borderWidth = 1
                };

                BarChart.data.datasets = new List<Dataset> { firstDataset };

                ChartJson = JsonConvert.SerializeObject(BarChart, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
                // Add options to increase the chart size

                BarChart.options = new Options
                {
                    responsive = true,

                };
                // Serialize the BarChart object to JSON using System.Text.Json
                var options = new System.Text.Json.JsonSerializerOptions
                {
                    WriteIndented = true,
                    IgnoreNullValues = true
                };
                ChartJson = System.Text.Json.JsonSerializer.Serialize(BarChart, options);
                ChartJsons.Add(ChartJson);
            }
            catch (Exception e)
            {
                Console.WriteLine("Error initializing the bar chart inside Statistics.cshtml.cs: " + e.Message);
                throw e;
            }
        }
        private void SetUpPieChart(Dictionary<string, int> dataToDisplay, string label, string yAxisLabel)
        {
            try
            {
                BarChart.type = "pie";

                var labelsArray = new List<string>();
                var dataArray = new List<double>();
                foreach (var data in dataToDisplay)
                {
                    labelsArray.Add(data.Key);
                    dataArray.Add(data.Value);
                }
                BarChart.data.labels = labelsArray;

                var firstDataset = new Dataset
                {
                    label = label,
                    data = dataArray.ToArray(),
                    backgroundColor = ["rgba(54, 162, 235, 0.5)", "rgba(255, 99, 132, 0.5)", "rgba(75, 192, 192, 0.5)", "rgba(255, 206, 86, 0.5)", "rgba(153, 102, 255, 0.5)"],
                    borderColor = ["rgba(75, 192, 192, 1)", "rgba(255, 99, 132, 1)", "rgba(75, 192, 192, 1)", "rgba(255, 206, 86, 1)", "rgba(153, 102, 255, 1)"],
                    borderWidth = 1
                };

                BarChart.data.datasets = new List<Dataset> { firstDataset };

                ChartJson = JsonConvert.SerializeObject(BarChart, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
                // Add options to increase the chart size

                BarChart.options = new Options
                {
                    responsive = true,

                };
                // Serialize the BarChart object to JSON using System.Text.Json
                var options = new System.Text.Json.JsonSerializerOptions
                {
                    WriteIndented = true,
                    IgnoreNullValues = true
                };
                ChartJson = System.Text.Json.JsonSerializer.Serialize(BarChart, options);
                ChartJsons.Add(ChartJson);
            }
            catch (Exception e)
            {
                Console.WriteLine("Error initializing the bar chart inside Statistics.cshtml.cs: " + e.Message);
                throw e;
            }
        }
        private void SetUpDogChart(Dictionary<string, int> dataToDisplay, string label, string yAxisLabel)
        {
            try
            {
                BarChart.type = "doughnut";

                var labelsArray = new List<string>();
                var dataArray = new List<double>();
                foreach (var data in dataToDisplay)
                {
                    labelsArray.Add(data.Key);
                    dataArray.Add(data.Value);
                }
                BarChart.data.labels = labelsArray;

                var firstDataset = new Dataset
                {
                    label = label,
                    data = dataArray.ToArray(),
                    backgroundColor = ["rgba(54, 162, 235, 0.5)", "rgba(255, 99, 132, 0.5)", "rgba(75, 192, 192, 0.5)", "rgba(255, 206, 86, 0.5)", "rgba(153, 102, 255, 0.5)"],
                    borderColor = ["rgba(75, 192, 192, 1)", "rgba(255, 99, 132, 1)", "rgba(75, 192, 192, 1)", "rgba(255, 206, 86, 1)", "rgba(153, 102, 255, 1)"],
                    borderWidth = 1
                };

                BarChart.data.datasets = new List<Dataset> { firstDataset };

                ChartJson = JsonConvert.SerializeObject(BarChart, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
                // Add options to increase the chart size

                BarChart.options = new Options
                {
                    responsive = true,

                };
                // Serialize the BarChart object to JSON using System.Text.Json
                var options = new System.Text.Json.JsonSerializerOptions
                {
                    WriteIndented = true,
                    IgnoreNullValues = true
                };
                ChartJson = System.Text.Json.JsonSerializer.Serialize(BarChart, options);
                ChartJsons.Add(ChartJson);
            }
            catch (Exception e)
            {
                Console.WriteLine("Error initializing the bar chart inside Statistics.cshtml.cs: " + e.Message);
                throw e;
            }
        }
        private void SetUpPolarAreaChart(Dictionary<string, int> dataToDisplay, string label, string yAxisLabel)
        {
            try
            {
                BarChart.type = "polarArea";

                var labelsArray = new List<string>();
                var dataArray = new List<double>();
                foreach (var data in dataToDisplay)
                {
                    labelsArray.Add(data.Key);
                    dataArray.Add(data.Value);
                }
                BarChart.data.labels = labelsArray;

                var firstDataset = new Dataset
                {
                    label = label,
                    data = dataArray.ToArray(),
                    backgroundColor = ["rgba(54, 162, 235, 0.5)", "rgba(255, 99, 132, 0.5)", "rgba(75, 192, 192, 0.5)", "rgba(255, 206, 86, 0.5)", "rgba(153, 102, 255, 0.5)"],
                    borderColor = ["rgba(75, 192, 192, 1)", "rgba(255, 99, 132, 1)", "rgba(75, 192, 192, 1)", "rgba(255, 206, 86, 1)", "rgba(153, 102, 255, 1)"],
                    borderWidth = 1
                };

                BarChart.data.datasets = new List<Dataset> { firstDataset };

                ChartJson = JsonConvert.SerializeObject(BarChart, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
                // Add options to increase the chart size

                BarChart.options = new Options
                {
                    responsive = true,

                };
                // Serialize the BarChart object to JSON using System.Text.Json
                var options = new System.Text.Json.JsonSerializerOptions
                {
                    WriteIndented = true,
                    IgnoreNullValues = true
                };
                ChartJson = System.Text.Json.JsonSerializer.Serialize(BarChart, options);
                ChartJsons.Add(ChartJson);
            }
            catch (Exception e)
            {
                Console.WriteLine("Error initializing the bar chart inside Statistics.cshtml.cs: " + e.Message);
                throw e;
            }
        }
        private void SetClientDemographicsChart()
        {
            var clientDemographics = db.GetClientDemographics();
            var dataToDisplay = new Dictionary<string, int>(clientDemographics);
            SetUpBarChart(dataToDisplay, "Client Demographics", "Number of Clients");
        }

        private void SetTopRevenueGeneratingClientsChart()
        {
            var topRevenueClients = db.GetTopRevenueGeneratingClients();
            var dataToDisplay = new Dictionary<string, int>(topRevenueClients);
            SetUpLineChart(dataToDisplay, "Top Revenue Generating Clients", "Total Revenue");
        }

        private void SetTopPerformingServicesChart()
        {
            var topServices = db.GetTopPerformingServices();
            var dataToDisplay = new Dictionary<string, int>(topServices);
            SetUpBarChart(dataToDisplay, "Top Performing Services", "Total Income");
        }

        private void SetServiceRequestDistributionChart()
        {
            var serviceRequestDistribution = db.GetServiceRequestDistribution();
            var dataToDisplay = new Dictionary<string, int>(serviceRequestDistribution);
            SetUpLineChart(dataToDisplay, "Service Request Distribution", "Number of Requests");
        }

        private void SetMonthlyServiceRequestTrendsChart()
        {
            var monthlyTrends = db.GetMonthlyServiceRequestTrends();
            var dataToDisplay = new Dictionary<string, int>(monthlyTrends);
            SetUpBarChart(dataToDisplay, "Monthly Service Request Trends", "Number of Requests");
        }

        private void SetTotalRequestsPerServiceChart()
        {
            var totalRequests = db.GetTotalRequestsPerService();
            var dataToDisplay = new Dictionary<string, int>(totalRequests);
            SetUpBarChart(dataToDisplay, "Total Requests Per Service", "Number of Requests");
        }

        private void SetTotalServiceDaysPerServiceChart()
        {
            var totalServiceDays = db.GetTotalServiceDaysPerService();
            var dataToDisplay = new Dictionary<string, int>(totalServiceDays);
            SetUpPolarAreaChart(dataToDisplay, "Total Service Days Per Service", "Total Service Days");
        }

        private void SetServiceIncomeContributionChart()
        {
            var serviceIncomeContribution = db.GetServiceIncome();
            var dataToDisplay = new Dictionary<string, int>(serviceIncomeContribution);
            SetUpBarChart(dataToDisplay, "Service Income Contribution", "Total Income");
        }

        private void SetServiceDurationAnalysisChart()
        {
            var serviceDuration = db.GetServiceDurationAnalysis();
            var dataToDisplay = new Dictionary<string, int>(serviceDuration);
            SetUpBarChart(dataToDisplay, "Service Duration Analysis", "Duration Days");
        }

        private void SetSalaryChart()
        {
            var salaries = db.GetLawyerSalaries();
            var dataToDisplay = new Dictionary<string, int>();
            foreach (var (lawyerName, salary) in salaries)
            {
                dataToDisplay.Add(lawyerName, salary);
            }
            SetUpBarChart(dataToDisplay, "Average Salary of Employees", "Salary");
        }

        private void SetTopPerformingLawyersChart()
        {
            var topLawyers = db.GetTopPerformingLawyers();
            var dataToDisplay = new Dictionary<string, int>(topLawyers);
            SetUpPieChart(dataToDisplay, "Top Performing Lawyers", "Total Tasks");
        }

        private void SetMonthlyRevenueTrendChart()
        {
            var monthlyRevenueTrend = db.GetMonthlyRevenueTrend();
            var dataToDisplay = new Dictionary<string, int>(monthlyRevenueTrend);
            SetUpLineChart(dataToDisplay, "Monthly Revenue Trend", "Total Revenue");
        }

        private void SetAverageTransactionAmountPerClientChart()
        {
            var avgTransactionAmount = db.GetAverageTransactionAmountPerClient();
            var dataToDisplay = new Dictionary<string, int>(avgTransactionAmount);
            SetUpBarChart(dataToDisplay, "Average Transaction Amount Per Client", "Average Amount");
        }

        private void SetBillApprovalRateChart()
        {
            var billApprovalRate = db.GetBillApprovalRate();
            var dataToDisplay = new Dictionary<string, int>(billApprovalRate);
            SetUpDogChart(dataToDisplay, "Bill Approval Rate", "Total Bills");
        }

        private void SetBillStatusAnalysisChart()
        {
            var billStatus = db.GetBillStatusAnalysis();
            var dataToDisplay = new Dictionary<string, int>(billStatus);
            SetUpDogChart(dataToDisplay, "Bill Status Analysis", "Total Bills");
        }
    }
}
