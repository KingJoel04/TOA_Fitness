using System.Windows.Forms;

namespace TOA_Fitness
{
    // Remembers which membership the logged-in user has chosen while the app is running.
    // Any page can read or set it, e.g. UserSession.Membership = "Platinum";
    public static class UserSession
    {
        // "None", "Silver", "Gold" or "Platinum"
        public static string Membership = "None";

        // Only Platinum includes Personal Training
        public static bool IsPlatinum
        {
            get { return Membership == "Platinum"; }
        }

        // Opens the Personal Trainer page if the user is Platinum.
        // Otherwise shows a message and stays on the current page.
        // Call it from any sidebar: UserSession.OpenTrainer(this);
        public static void OpenTrainer(Form current)
        {
            if (!IsPlatinum)
            {
                MessageBox.Show(
                    "Personal Trainer is only available to Platinum members.\n" +
                    "Please upgrade your membership on the Membership page.",
                    "Platinum Members Only",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            PersonalTriner trainer = new PersonalTriner();
            trainer.Show();
            current.Hide();
        }
    }
}
