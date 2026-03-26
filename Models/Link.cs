using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ResumeTemplater.Models
{
  // Additional Challenge
	public class Link
	{
		public enum LinkType{
      LinkedIn,
      GitHub,
    }
		public string URLPath { get; set; }
	}
}