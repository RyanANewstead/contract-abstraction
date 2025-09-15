using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskAI.DAL.Entities
{
    public class Organisation
    {
        public Guid Id { get; set; }
        public string OrganisationName { get; set; }
        public string? ABN { get;set; }
        public bool EnforceMFA { get;set; }
        public bool EnableSSO { get;set; }
        public bool EnableAutoSSORegistration { get; set; }
        public string? EntityID { get; set; }
        public string? LoginURL { get; set; }
        public string? SigningCertificate { get; set; }
		public bool SkipEmailVerification { get; set; }
        public string? EmailDomainMask { get; set; }
        public string? SubscriptionPlan { get; set; } //SubscriptionPlan is the StripeProductPriceId
        public string? StripeSubscriptionId { get; set; } //StripeSubscriptionId is the Stripe Subscription ID

        public string? AssistantName { get; set; }
        public string? AIInstructions { get; set; }
        public List<AIDocument> AIDocuments { get; set; }
        public string? AIAssistantId { get; set; }
        public string? AIAssistantTargetWebsite { get; set; }
        public bool ShowAssistant { get; set; }
        public string? VectorStoreId { get; set; }
        public bool EnableLandingPage { get; set; }
        public bool ActiveSubscription { get; set; }
        public string? StripeCustomerId { get; set; }
        public bool WizardCancelled{get;set;}
        public DateTime SubscriptionEndDate { get; set; } 
        public decimal AssistantTemperature{get;set;}=0;
        public string? IFrameInitialPrompt{get;set;}
        public bool IFrameShowAssistantOnLoad{get;set;}
        public bool IFrameMaximizeAssistantOnLoad{get;set;}
        public bool EnableIFrame{get;set;}
        public bool EnableLandingPageSSO{get;set;}
        public string? LandingPageSSOEntityID{get;set;}
        public string? LandingPageSSOLoginURL{get;set;}
        public string? LandingPageSSOSigningCertificate{get;set;}
        public string? LandingPageUrlTag{get;set;}
        public string? DisclaimerText{get;set;} = "AI Assistants can make mistakes. Check important information against other sources.";
        public string? RCAPI{get;set;}
        public string? RCAPIClientId{get;set;}
        public string? RCAPISecret{get;set;}

    }
}
