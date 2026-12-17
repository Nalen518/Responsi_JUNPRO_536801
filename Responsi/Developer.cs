namespace Responsi
{
    
    internal abstract class Developer
    {
        // Encapsulation: private fields, checked through properties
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
    }


    // Inheritance: both types reuse everything in Developer
    internal class FulltimeDeveloper : Developer
    {
        public override string ContractStatus => "Fulltime";
    }


    internal class FreelanceDeveloper : Developer
    {
        public override string ContractStatus => "Freelance";
    }
}
