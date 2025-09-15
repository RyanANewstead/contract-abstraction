using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AskAI.DAL.Services;
using Markdig;


namespace AskAI.WebApp.Pages
{
    public class TermsModel : PageModel
    {
        private readonly SettingService _settingService;
        public TermsModel(SettingService settingService)
        {
            _settingService = settingService;
        }
        [BindProperty]
        public string? TermsOfService { get; set; }
        public void OnGet()
        {
            TermsOfService = MarkdownToHtml(_settingService.GetSettings().TermsOfService);
        }
        public static string MarkdownToHtml(string markdown)
        {
            return Markdown.ToHtml(markdown ?? string.Empty, new MarkdownPipelineBuilder().UseAdvancedExtensions().Build());
        }
    }
}
