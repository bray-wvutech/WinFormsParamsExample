using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsParamsExample;

// classes also have access modifiers
// lets use this opportunity to talk about "internal"
// this is the default access modifier for a class
// or what gets used if you leave off the access modifier
// it means it is available within "this assembly" or "this project"
// we will not be doing multiple project solutions in this class
// so feel free to change this to public if you want
// as you will sometimes get errors about internal being "inconsistent with"
// or "less accessible than" something else
internal class AccessTester
{
    public void PublicMethod() { MessageBox.Show("public"); }
    protected void ProtectedMethod() { MessageBox.Show("protected"); }
    private void PrivateMethod() { MessageBox.Show("private"); }

    // what is the default if we leave off the access modifier?
    void DefaultMethod() { MessageBox.Show("default"); }

    public void PublicMethodCallingOtherMethods()
    {
        ProtectedMethod();
        PrivateMethod();
    }

    // field for testing parameter passing
    // in C# you don't generally want to use public fields
    // you want to use properties instead
    // we will cover properties later
    public int value;
}
