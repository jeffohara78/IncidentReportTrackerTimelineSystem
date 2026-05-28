using System;

namespace IncidentReportTracker
{
    // UPDATE ADDED 05/28/2026:
    // Represents one timeline note added to an incident.
    public class IncidentNote
    {
        public string NoteText { get; set; }

        public DateTime DateAdded { get; set; }

        // Needed for JSON loading.
        public IncidentNote()
        {
        }

        public IncidentNote(string noteText)
        {
            NoteText = noteText;

            // Automatically records when the note was created.
            DateAdded = DateTime.Now;
        }
    }
}