using JobBoardAnalytics.Data;
using Microsoft.EntityFrameworkCore;

// ════ REVISION CHECKPOINT — TODO GUIDE — built live in class, never pre-finished code ════
// This file intentionally contains ONLY TODO comments for TODAY's new content (Blocks 2-5 +
// Guided Practice). If a live demo breaks, open Complete_Solution instead.
// (Rule: Live-Coding Artifact Is a TODO Guide, Not Working Code)

// ── TODO 1 (Block 2 — JobPostingEvent entity) ─────────────────────────────
// Create Data/JobPostingEvent.cs — Id, EventType, EventDate, Note, JobId, Job navigation.
// Add the Events collection to JobEntity. Add the DbSet + OnModelCreating block to
// JobBoardContext. Then: dotnet ef migrations add AddJobPostingEvents; dotnet ef database update.

// ── TODO 2 (Block 3 — N+1 demo then fix) ──────────────────────────────────
// Live-code the WRONG version first (query inside a foreach over Companies), run it, delete it.
// Then the FIX: context.Companies.Select(c => new { c.Name, JobCount = c.Jobs.Count })
//   .AsNoTracking().ToListAsync().
// Then Include/ThenInclude: context.Jobs.Include(j => j.Company).Include(j => j.Events)
//   .AsNoTracking().ToListAsync() — print each job with its company and event history.

// ── TODO 3 (Block 4 — Stored Procedure + CTE/Window Function) ────────────
// Create Data/TopCompanyDto.cs (CompanyName, JobCount) and Data/TopPaidJobDto.cs
// (JobTitle, CompanyName, Salary, SalaryRank).
// Call usp_GetTopCompaniesByJobCount via context.Database.SqlQuery<TopCompanyDto>($"EXEC ...").
// Call the CTE + ROW_NUMBER() top-paid-job-per-company report the same way.

// ── TODO 4 (Block 5 — Index) ───────────────────────────────────────────────
// In SSMS: SET STATISTICS IO ON; run the Applications-by-CandidateId query (observe Scan).
// CREATE NONCLUSTERED INDEX IX_Applications_CandidateId ON Applications (CandidateId);
// Re-run the same query (observe Seek).

// ── TODO 5 (Guided Practice — New Hire Digest report) ──────────────────────
// Combine everything above into one report: Company job counts, Stored-Procedure-confirmed
// top 3, CTE top-paid-per-company, add one new JobPostingEvent ("Boosted"), confirm the index
// exists via sys.indexes. See Student Guide's Guided Practice section for full requirements.

namespace JobBoardAnalytics
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Revision Checkpoint: Phase 3 Consolidation ===\n");

            using var context = new JobBoardContext();

            Console.WriteLine("Companies, Jobs, Candidates, Applications already seeded by");
            Console.WriteLine("RevisionPreInit.sql — confirm the starting state:");

            var companies = await context.Companies.ToListAsync();
            Console.WriteLine($"\nCompanies: {companies.Count}");
            foreach (var c in companies)
            {
                Console.WriteLine($"  [{c.Id}] {c.Name} ({c.Industry})");
            }

            // TODO: build everything above, live, following the Instructor Guide.

            Console.WriteLine("\n=== Session Complete ===");
        }
    }
}
