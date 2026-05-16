using System;
using System.Collections.Generic;
using System.Text;

namespace No1.FaraBank.TestsCommons;

public class TestSetupException(string message) : Exception(message)
{
}