namespace WinFormsParamsExample
{
    public partial class MainForm : Form
    {
        // method "layout" or "pieces"
        // super similar to Java
        // access_modifier return_type MethodName(parameterList)
        // remember our naming convention is to use
        // PascalCase for MethodName
        // camelCase for parameterList
        // and to use "block style" curly braces
        // (book 6.2)

        // you can view methods with different access modifiers
        // in the AccessTester class in AccessTester.cs
        private void btnAccessModifier1_Click(object sender, EventArgs e)
        {
            // while we are here lets also look at a few different ways
            // to declare a reference type or object
            // these are all equivalent
            // we don't have to worry about deallocationg or deleting
            // any of these because C# is GARBAGE COLLECTED
            // just like Java
            AccessTester tester1 = new AccessTester();
            AccessTester tester2 = new();
            var tester3 = new AccessTester();

            tester1.PublicMethod();
        }

        private void btnAccessModifier2_Click(object sender, EventArgs e)
        {
            AccessTester tester2 = new();

            // what happens if I try to access a protected or private method?
            // tester2.ProtectedMethod();
            // tester2.PrivateMethod();

            // can I call them indirectly through a public method?
            tester2.PublicMethodCallingOtherMethods();
        }

        // we do "functions" the same as in Java
        // just by setting the return type to something other than void
        // and returning a value using the return keyword
        private int AddTwoNumbers(int num1, int num2)
        {
            return num1 + num2;
        }

        private void btnReturnTypes_Click(object sender, EventArgs e)
        {
            int num = AddTwoNumbers(3, 5);
            MessageBox.Show(num.ToString());
        }

        // we can also use the return keyword by itself for flow control
        private void FlowControl(bool condition)
        {
            MessageBox.Show("Before return");
            if (condition)
            {
                return;
            }
            MessageBox.Show("After return");
        }

        private void btnFlowControl_Click(object sender, EventArgs e)
        {
            FlowControl(true);
        }

        // now let's look at parameters and how their values work

        // we can give parameters default values
        // (book 6.3)
        private void DefaultParameterExample(int num1, int num2 = 5)
        {
            int answer = num1 + num2;
            MessageBox.Show(answer.ToString());
        }

        private void btnDefaultParamValue_Click(object sender, EventArgs e)
        {
            DefaultParameterExample(3, 10);
            DefaultParameterExample(3);
        }

        // what happens to a parameter when we change its value
        // by default, parameters are passed by value that means we make a copy
        // and pass that copy in

        // int example
        private void ChangeInt(int num)
        {
            num = 99;
        }

        private void btnChangeInt_Click(object sender, EventArgs e)
        {
            int localNum = 42;
            MessageBox.Show("Before ChangeInt: " + localNum);
            ChangeInt(localNum);
            MessageBox.Show("After ChangeInt: " + localNum);
            // SIDEBAR while we are here
            // why can we use localNum here without calling ToString?
            // when the following won't compile
            //MessageBox.Show(localNum);
        }

        // string example
        private void ChangeString(string str)
        {
            // remember strings are immutable
            // so "Goodbye" creates a new string object
            str = "Goodbye";
        }

        private string ReturnString()
        {
            return "Goodbye";
        }

        private void btnChangeString_Click(object sender, EventArgs e)
        {
            string localString = "Hello";
            MessageBox.Show("Before ChangeString: " + localString);
            ChangeString(localString);
            MessageBox.Show("After ChangeString: " + localString);
            // what happens here?
            // does this change the value of localString?  why?
            localString = ReturnString();
            MessageBox.Show("After ReturnString: " + localString);
        }

        // reference type example setting the objects fields
        private void ChangeObjectField(AccessTester tester)
        {
            tester.value = 66;
        }

        private void btnChangeObjectField_Click(object sender, EventArgs e)
        {
            var localTester = new AccessTester();
            localTester.value = 42;
            MessageBox.Show("Before ChangeObjectField: " + localTester.value);
            ChangeObjectField(localTester);
            MessageBox.Show("After ChangeObjectField: " + localTester.value);
        }

        // reference type example setting the object to a new object
        private void ChangeObject(AccessTester tester)
        {
            var t = new AccessTester();
            t.value = 23;
            tester = t;
        }

        private void btnChangeObject_Click(object sender, EventArgs e)
        {
            var localTester = new AccessTester();
            localTester.value = 42;
            MessageBox.Show("Before ChangeObject: " + localTester.value);
            ChangeObject(localTester);
            MessageBox.Show("After ChangeObject: " + localTester.value);
        }

        // can we pass a parameter by reference instead of making a copy?
        // yes we have in, out, and ref keywords
        // * out params must be set in method before returning
        // * ref params must be initialized before passing in
        // * in params are pass by reference but read-only in method,
        // why might we want this?

        // "ref"
        private void PassByRef(ref int num)
        {
            // what happens if we comment this out?
            num = 98;
        }

        private void btnPassByRef_Click(object sender, EventArgs e)
        {
            int localNum;
            // what happens if we comment this out?
            localNum = 1;
            MessageBox.Show("Before PassByRef: " + localNum);
            PassByRef(ref localNum);
            MessageBox.Show("After PassByRef: " + localNum);
        }

        // "out"
        private void PassByOut(out string str)
        {
            // what happens if we comment this out?
            str = "Heading out...";
        }

        private void btnPassByOut_Click(object sender, EventArgs e)
        {
            // string.Empty is the same as ""
            string localStr = string.Empty;
            MessageBox.Show("Before PassByOut: " + localStr);
            PassByOut(out localStr);
            MessageBox.Show("After PassByOut: " + localStr);
        }

        // "in"
        private void PassByIn(in int num)
        {
            // what happens if we uncomment this out?
            //num = 33;
            MessageBox.Show("In PassByIn: " + num);
        }

        private void btnPassByIn_Click(object sender, EventArgs e)
        {
            int num = 55;
            PassByIn(in num);
        }

        // what about if we pass an object by "in"?
        private void PassObjectByIn(in AccessTester tester)
        {
            // can we change the objects field values?
            //tester.value = 77;
            MessageBox.Show("In PassObjectByIn #1: " + tester.value);
            // what about the object itself?
            //var t = new AccessTester();
            //tester = t;
            MessageBox.Show("In PassObjectByIn #2: " + tester.value);
        }

        private void btnPassObjectByIn_Click(object sender, EventArgs e)
        {
            AccessTester tester = new();
            tester.value = 123;
            MessageBox.Show("Before PassObjectByIn: " + tester.value);
            PassObjectByIn(in tester);
        }

        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
