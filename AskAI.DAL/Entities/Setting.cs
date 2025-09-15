using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskAI.DAL.Entities
{
	public class Setting
	{
		public Guid Id { get; set; }
		public string? ApplicationName { get; set; }
		public string? Logo { get; set; }
		public string? SMTPServer { get; set; }
		public string? SMTPUsername { get; set; }
		public string? SMTPPassword { get; set; }
		public int? SMTPPort { get; set; }
		public bool SMTPSSL { get; set; }
		public string? SMTPSenderName { get; set; }
		public string? SMTPSenderEmail { get; set; }
		public string? CompanyName { get; set; }
		public string FavIcon { get; set; }
		public bool UseOrganisations{get;set;}
		public bool EnableSSO { get;set;}
		public bool EnableAutoRegistration { get; set; }
		public string? EntityID { get; set; }
		public string? LoginURL { get; set; }
		public string? SigningCertificate { get; set; }
		public string? APIUrl { get; set; }
		public NotificationTemplate DefaultNotificationTemplate { get; set; }
		public string? CompanyWebsite { get; set; }
		public bool EnableRegistration { get; set; }
		public string? ActiveItemBackgroundColor { get; set; }
		public string? ActiveItemBackgroundColorHover { get; set; }
		public string? ItemTextColor { get; set; }
		public string? DefaultOrganisationId { get; set; }
		public bool EnableOrganisationSSO { get; set; }
		public string? StripeSecretKey { get; set; }

		public string? StripeWebhookId { get; set; }
		public string? StripeWebhookSecret { get; set; }
		public string? OpenAIKey { get; set; }
		public bool UseFrontend { get; set; }
		public string? TermsOfService { get; set; }
		public string? SubscribeText{get;set;}
        public bool OrganisationsRequireSubscription { get; set; }
        public string? StripeCustomerPortalUrl { get; set; }
		public string? GuardRailPrompt{get;set;}
		 public string? StripeUsagePriceId { get; set; }
        public string? StripeMeterEventName { get; set; }
		public string? FrontEndRedirectUrl{get;set;}
	}
}
