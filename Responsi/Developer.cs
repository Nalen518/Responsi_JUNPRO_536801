namespace Responsi
{
    // Abstraction: a general developer cannot be created on its own
    internal abstract class Developer
    {
        // Encapsulation
        private string name = "";
        private int featuresCompleted;
        private int bugCount;


        public string Name
        {
            get => name;
            set => name = string.IsNullOrWhiteSpace(value)
                ? throw new ArgumentException("Developer name cannot be empty.")
                : value.Trim();
        }


        public int FeaturesCompleted
        {
            get => featuresCompleted;
            set => featuresCompleted = value >= 0 ? value
                : throw new ArgumentException("Features cannot be negative.");
        }


        public int BugCount
        {
            get => bugCount;
            set => bugCount = value >= 0 ? value
                : throw new ArgumentException("Bug count cannot be negative.");
        }


        public abstract string ContractStatus { get; }
        public abstract decimal CalculateScore();
        public abstract decimal CalculateSalary();


        public static Developer Create(string status, string name, int features, int bugs)
        {
            Developer d = status == "Freelance" ? new FreelanceDeveloper() : new FulltimeDeveloper();
            d.Name = name;
            d.FeaturesCompleted = features;
            d.BugCount = bugs;
            return d;
        }
    }


    // Inheritance and polymorphism
    internal class FulltimeDeveloper : Developer
    {
        private const decimal BaseSalary = 5_000_000m;


        public override string ContractStatus => "Fulltime";


        public override decimal CalculateScore() =>
            Math.Max(0m, 10m * FeaturesCompleted - 5m * BugCount);


        public override decimal CalculateSalary() => BaseSalary + CalculateScore() * 20_000m;
    }


    internal class FreelanceDeveloper : Developer
    {
        public override string ContractStatus => "Freelance";


        public override decimal CalculateScore()
        {
            if (FeaturesCompleted == 0) return 0m; // avoid dividing by zero
            return Math.Max(0m, 100m * (1m - 2m * BugCount / (3m * FeaturesCompleted)));
        }


        public override decimal CalculateSalary()
        {
            decimal score = CalculateScore();
            decimal rate = score >= 80 ? 500_000m : score >= 50 ? 400_000m : 250_000m;
            return rate * FeaturesCompleted;
        }
    }
}
