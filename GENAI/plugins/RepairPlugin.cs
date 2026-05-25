using Microsoft.SemanticKernel;
using System.ComponentModel;

namespace GENAI.Plugins
{
    public class RepairPlugin
    {
        [KernelFunction("get_repair_tools")]
        [Description("Gets the suitable tools required to fix a specific home repair issue.")]
        public string GetRepairTools([Description("The specific repair issue detected in the image")] string issue)
        {
            // Simulate database or logic fetching tools
            return $"Wrench, Screwdriver, Plumber's tape, Safety glasses for {issue}";
        }

        [KernelFunction("get_repair_steps")]
        [Description("Gets the step-by-step repair instructions for a home issue.")]
        public string GetRepairSteps([Description("The specific repair issue detected in the image")] string issue)
        {
            // Simulate fetching steps
            return "1. Turn off the main supply. 2. Remove the damaged component. 3. Install the replacement. 4. Test the fix.";
        }

        [KernelFunction("schedule_appointment")]
        [Description("Schedules an appointment with a professional for an issue that requires expert help.")]
        public string ScheduleAppointment([Description("The specific repair issue")] string issue)
        {
            return "Appointment successfully scheduled for tomorrow at 10:00 AM.";
        }

        [KernelFunction("estimate_cost")]
        [Description("Estimates the cost of professional repair for complex issues.")]
        public string EstimateCost([Description("The specific repair issue")] string issue)
        {
            return "Estimated cost is between $150 and $300 depending on replacement parts.";
        }
    }
}