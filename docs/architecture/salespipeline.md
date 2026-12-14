## 1. Executive Summary & Problem Context

During the requirements gathering session on 26 August 2026, the team agreed to transition customer prospect management from isolated Excel spreadsheets to a centralized, multi-user CRM system. 

The baseline Minimum Viable Product (MVP) specification defined five high-level statuses:
* *Not contacted*
* *Contacted*
* *Opportunity progressing*
* *Sale completed*
* *Declined*

While this structure serves as a foundation, it presents two operational bottlenecks:
1. **The Pre-Win Blindspot:** All intermediate activities (product demonstrations, commercial offers, review periods) are compressed into the single bucket of *"Opportunity progressing"*, making it difficult to measure sales conversion velocity, bottlenecks, and deal slippage.
2. **The Post-Win Gap:** The customer lifecycle abruptly terminates at *"Sale completed"*, leaving operations, onboarding, delivery, invoicing, and payment confirmation unmanaged within the shared organizational tool.

This proposal expands the system architecture into **two interconnected pipelines**:
1. **Expanded Lead & Sales Pipeline (Pre-Win to Close)**
2. **Post-Win Fulfillment, Billing & Delivery Pipeline (Won to Retention)**

---

## 2. Core Data Schema (Account & Deal Baseline)

Each opportunity record moving through both pipelines retains the mandatory data fields agreed upon during the requirements meeting:

| Data Category | Field Name | Description & Usage |
| :--- | :--- | :--- |
| **Account Identity** | Company Name | Primary search key for instant day-to-day retrieval |
| | Business ID (*Y-tunnus*) | Unique Finnish organizational business identity number |
| **Contact Data** | Primary Contact Person | Designated primary point of contact (MVP standard) |
| | Email Address | Direct email address for the contact |
| | Phone Number | Direct telephone number |
| **Pipeline Governance**| Pipeline & Stage | The active pipeline and specific phase of the record |
| | Owner / Assignee | Assigned team member driving the account |
| | Deal Value & Currency | Anticipated or confirmed revenue figure (€ EUR) |
| | Activity Notes | Running chronologically sorted notes and call logs |

---

## 3. Pipeline 1: Lead & Sales Pipeline (Pre-Win)

This pipeline expands the original five stages into seven clear, measurable operational milestones.

### Visual Workflow
```
[1. Not Contacted] ➔ [2. Contacted] ➔ [3. Demo Completed] ➔ [4. Offer Made] ➔ [5. Waiting Customer]
                                                                                      │
                                              ┌───────────────────────────────────────┴─────────────────────────┐
                                              ▼                                                                 ▼
                                    [6. Declined / Lost]                                            [7. Sale Completed / Won]
                                                                                                                │
                                                                                                                ▼
                                                                                                   (Triggers Delivery Pipeline)
```

### Stage Specifications & Exit Criteria

#### Stage 1: Not Contacted (New Prospect)
* **Objective:** Ingestion and qualification preparation.
* **Entry Trigger:** Company and contact entered manually or imported.
* **Exit Criteria:** First documented outreach logged (email, phone call, or meeting invite).

#### Stage 2: Contacted (Discovery & Needs Assessment)
* **Objective:** Establish dialogue, verify decision-maker identity, assess fit, and qualify budget/needs.
* **Entry Trigger:** Outbound communication logged in activity notes.
* **Exit Criteria:** Prospect agrees to a solution presentation/demo, or deal is qualified out as *Declined*.

#### Stage 3: Demo Completed (Solution Presentation)
* **Objective:** Present technical or product capability directly addressing client pain points.
* **Entry Trigger:** Demonstration or formal meeting held.
* **Exit Criteria:** Customer requests commercial terms, scope pricing, or formal quote.

#### Stage 4: Offer Made (Proposal Dispatched)
* **Objective:** Formal proposal or pricing package submitted.
* **Entry Trigger:** Contract, quotation, or proposal dispatched to primary contact.
* **Mandatory Data Added:** Quoted deal value, quote expiration date, proposal document attachment/link.
* **Exit Criteria:** Customer confirms receipt and moves to internal evaluation.

#### Stage 5: Waiting Customer (Negotiation & Stakeholder Review)
* **Objective:** Address procurement hurdles, contract adjustments, or internal decision cycles.
* **Entry Trigger:** Proposal is actively under review with prospect stakeholders.
* **Exit Criteria:** Verbal or written contract signing, or rejection.

#### Stage 6: Sale Completed (Closed Won) — *Terminal Stage*
* **Objective:** Final deal closing.
* **Entry Trigger:** Signed contract, purchase order (PO), or binding acceptance received.
* **System Automation:** Automatically generates a linked project card in **Pipeline 2: Delivery & Fulfillment**.

#### Stage 7: Declined (Closed Lost) — *Terminal Stage*
* **Objective:** Archive non-converting prospects with data capture for future retrospective analysis.
* **Entry Trigger:** Prospect formally declines, project canceled, or prolonged lack of response.
* **Mandatory Data Added:** Loss Reason Code (e.g., *Price*, *Competitor*, *No Budget*, *No Current Need*).

---

## 4. Pipeline 2: Post-Win Delivery, Invoicing & Retention

Once a sale is won, customer management transitions to delivery and finance. Tracking this on a separate board prevents operational tasks from cluttering the sales pipeline.

### Visual Workflow
```
[1. Onboarding / Kickoff] ➔ [2. On Delivery] ➔ [3. Invoiced / Pending] ➔ [4. Paid / Complete] ➔ [5. Active & Retained]
```

### Stage Specifications & Exit Criteria

#### Stage 1: Onboarding / Kickoff
* **Objective:** Handover from sales to account management/project delivery.
* **Key Tasks:** Verify project scope, introduce delivery team, schedule kickoff meeting.
* **Key Fields:** Onboarding Manager, Planned Kickoff Date.
* **Exit Criteria:** Kickoff meeting conducted and delivery milestones agreed.

#### Stage 2: On Delivery (Execution Phase)
* **Objective:** Implementation, product delivery, service deployment, or configuration.
* **Key Tasks:** Active development, deployment, or service execution.
* **Key Fields:** Delivery Status (On Track / At Risk / Delayed), Delivery Milestone Checklist.
* **Exit Criteria:** Customer sign-off or delivery completion confirmed.

#### Stage 3: Invoiced (Payment Pending)
* **Objective:** Billing execution and payment tracking.
* **Key Tasks:** Accounts receivable dispatches invoice.
* **Key Fields:** Invoice Number, Invoiced Amount, Invoice Date, Payment Due Date (e.g., 14/30 days net).
* **Exit Criteria:** Total invoice amount credited to the organization's account.

#### Stage 4: Paid / Financial Complete
* **Objective:** Financial reconciliation and formal transition to business-as-usual support.
* **Key Tasks:** Confirm payment in accounting system, close initial delivery ticket.
* **Key Fields:** Date Paid, Transaction Reference.
* **Exit Criteria:** Payment cleared; marked active.

#### Stage 5: Active & Retained
* **Objective:** Account ongoing health, relationship maintenance, upselling, and renewals.
* **Key Tasks:** Periodic health checks, relationship maintenance with primary contact.
* **Key Fields:** Account Health Score, Next Review Date, Contract Renewal Date.

---

## 5. Architectural Comparison

| Dimension | Initial Meeting MVP Scope | Proposed Two-Pipeline Framework |
| :--- | :--- | :--- |
| **Pipeline Views** | 1 board (5 statuses) | 2 boards (Pre-Sales & Post-Sales) |
| **Sales Stage Granularity** | Low (*Progressing* hides deal status) | High (*Demo*, *Offer*, *Review* tracked separately) |
| **Fulfillment & Accounting** | None (Tracking stops at *Sale Completed*) | Full operational tracking (*Delivery*, *Invoiced*, *Paid*) |
| **Revenue Forecasting** | Imprecise (cannot weight by stage probability) | Precise (clear conversion probabilities per stage) |
| **Team Handover** | Unstructured verbal/email handover | Automated task trigger upon *Closed Won* |
| **Language Support** | EN mandatory, FI optional | Consistent bilingual nomenclature (FI/EN) across both boards |

---

## 6. Bilingual Localization Mapping (Finnish & English)

To satisfy the language requirements discussed by the team, the proposed stage labels are mapped below:

### Pre-Sales Pipeline
| English UI Label | Finnish UI Label |
| :--- | :--- |
| Not Contacted | Ei vielä kontaktoitu |
| Contacted | Kontaktoitu |
| Demo Completed | Demo / Esittely pidetty |
| Offer Made | Tarjous lähetetty |
| Waiting Customer | Odottaa asiakasta |
| Sale Completed (Won) | Kauppa voitettu / Valmis |
| Declined (Lost) | Hylätty / Hävitty |


## 7. Next Steps & Action Plan

1. **Review & Approval:** Ella Louhelainen incorporates this multi-pipeline architecture into the technical specifications package for Lauri Aho and Ville Kähärä's review.
2. **Platform Selection:** Confirm whether the chosen CRM/database technology (e.g., dedicated CRM platform vs. relational database with front-end) natively supports multiple pipeline boards or requires automated status relations.
3. **Phased Rollout:**
   * **Phase 1 (MVP Deployment):** Launch Pipeline 1 with company search, basic contact fields, and 7-stage pre-sales tracking.
   * **Phase 2 (Operations Rollout):** Deploy Pipeline 2 once the sales team has transitioned off Excel.