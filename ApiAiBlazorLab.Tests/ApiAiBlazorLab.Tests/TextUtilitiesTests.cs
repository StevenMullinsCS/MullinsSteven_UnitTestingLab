using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
namespace ApiAiBlazorLab.Tests
{
    public class TextUtilitiesTests
    {
        // The cat fact that I am using to test the code. This should be the output anytime normalization does occur.
        string expectedNormalized = "Cats can jump up to six times their length.";
        // The failure message in the event a fact is unavailable due to being null, an empty string. 
        string expectedFail = "No Fact Available.";

        [Fact]
        public void TestNullInput()
        {
            string? nullInput = null;
            string result = TextUtilities.NormalizeFact(nullInput);
            Assert.Equal(expectedFail, result);
        }
        [Fact]
        public void TestEmptyString()
        {
            string? emptyString = "";
            string result = TextUtilities.NormalizeFact(emptyString);
            Assert.Equal(expectedFail, result);
        }
        [Fact]
        public void TestMissingPeriod()
        {
            string? missingPeriodInput = "Cats can jump up to six times their length";
            string normalizedFact = TextUtilities.NormalizeFact(missingPeriodInput);
            Assert.Equal(expectedNormalized, normalizedFact);
        }
        [Fact]
        public void TestExistingPeriod()
        {
            string? existingPeriodInput = "Cats can jump up to six times their length.";
            string normalizedFact = TextUtilities.NormalizeFact(existingPeriodInput);
            Assert.Equal(expectedNormalized, normalizedFact);
        }
        [Fact]
        public void TestExtraWhitespace()
        {
            string? extraWhitespaceInput = "                                                   Cats can jump up to six times their length.                                                                                     ";
            string normalizedFact = TextUtilities.NormalizeFact(extraWhitespaceInput);
            Assert.Equal(expectedNormalized, normalizedFact);
        }

        
    }
}
