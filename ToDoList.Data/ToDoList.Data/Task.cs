using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;


namespace ToDoApp.Data
{
    public class Task
    {
         
        public int ID { get; set; }          
        public string Title { get; set; }    
        public string Description { get; set; } 
        public bool IsDone { get; set; }     
    }
}

