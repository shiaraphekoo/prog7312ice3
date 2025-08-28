namespace progice3
{
    public partial class Form1 : Form
    {
        private LinkedListManager storyList;
        private string[] storyArray;
        private int currentIndex = 0;

        public Form1()
        {
            InitializeComponent();
            storyList = new LinkedListManager();
            LoadData();
            storyList.Sort();
            storyArray = storyList.GetStoryArray();
            DisplayFullStory();
        }

        private void LoadData()
        {
            storyList.AddNode(3, "With every line of code mastered, Alex gains experience points, leveling up and unlocking new abilities like Debugging Dash and Algorithmic Aura.");
            storyList.AddNode(12, "The tale of Alex, the IT student-turned-digital-legend, is forever etched in the annals of Cybersphere, inspiring aspiring programmers to pursue their dreams.");
            storyList.AddNode(4, "The Firewall Fortress looms ahead, its defenses formidable, but Alex's mastery of cybersecurity allows them to breach the walls with a series of perfectly timed hacks.");
            storyList.AddNode(2, "Armed with a trusty keyboard and a digital sword, Alex enters the Coding Caverns, where bugs and glitches guard the treasures of programming wisdom.");
            storyList.AddNode(1, "In the virtual realm of Cybersphere, our hero, Alex, a determined IT student, embarks on an epic quest for knowledge.");
            storyList.AddNode(7, "Along the journey, Alex forges alliances with NPC coders, forming a guild known as 'Syntax Sentinels,' united by their dedication to digital mastery.");
            storyList.AddNode(10, "Victory is hard-won, but Alex's leadership and IT prowess lead to the defeat of the Malware Marauders, restoring peace to Cybersphere.");
            storyList.AddNode(11, "Celebrated as a digital hero, Alex stands at the forefront of innovation, using the knowledge gained to create groundbreaking applications that shape the future of technology.");
            storyList.AddNode(9, "In a climactic battle, Alex and the Syntax Sentinels engage in a virtual war, using complex algorithms and strategic thinking to outwit the Malware Marauders' schemes.");
            storyList.AddNode(5, "Inside the fortress, a virtual reality riddle awaits – a puzzle that can only be solved by applying principles of encryption and decryption learned during countless late-night study sessions.");
            storyList.AddNode(6, "Emerging victorious, Alex discovers the hidden Repository of the Ancients, a collection of long-lost IT texts rumored to contain the ultimate programming language.");
            storyList.AddNode(8, "The guild faces its nemesis in the form of the Malware Marauders, a rival group aiming to spread chaos and disrupt the digital realm.");
        }

        private void DisplayFullStory()
        {
            richTextBoxFullStory.Text = storyList.GetFullStory();
        }

        private void DisplayCurrentLine()
        {
            labelCurrentLine.Text = storyArray[currentIndex];
        }

        private void btnFullView_Click(object sender, EventArgs e)
        {
            panelFullView.Visible = true;
            panelLineView.Visible = false;
        }

        private void btnLineView_Click(object sender, EventArgs e)
        {
            panelFullView.Visible = false;
            panelLineView.Visible = true;
            DisplayCurrentLine();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentIndex < storyArray.Length - 1)
            {
                currentIndex++;
                DisplayCurrentLine();
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (currentIndex > 0)
            {
                currentIndex--;
                DisplayCurrentLine();
            }
        }
    }
}