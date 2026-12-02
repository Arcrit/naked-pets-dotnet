# The Naked Pets

Self-service appointment booking for an independent dog-grooming studio with one groomer, who handles one dog at a time.

## Language

### Scheduling

**Grooming Day**:
One calendar date on which the **Groomer** works, together with that date's **Working Stretches** and **Appointments**. No two of its reserving **Appointments** may overlap.
_Avoid_: Diary, calendar, agenda, schedule

**Working Stretch**:
An uninterrupted span of working time on a **Grooming Day**, bounded by opening, the lunch break, or closing. An **Appointment** fits entirely inside one.
_Avoid_: Shift, period, slot, opening hours

**Weekly Schedule**:
The studio's recurring pattern of open days and their **Working Stretches**.
_Avoid_: Opening hours, roster, timetable

**Appointment**:
A commitment between a **Dog Owner** and the studio to groom one **Dog** with one **Agreed Service** at a set start time. It is either booked or cancelled; a cancelled one no longer reserves its time.
_Avoid_: Booking, reservation, slot

**Booking Horizon**:
The furthest calendar date on which an **Appointment** can currently be booked: 16 weeks after today. It moves forward one date each morning at 07:00 studio time.
_Avoid_: Booking window, advance limit, cutoff

### Services

**Service Catalog**:
The set of **Offerings** the studio currently sells.
_Avoid_: Price list, menu

**Service**:
A kind of grooming work the studio performs, known by its name, such as Bath & Brush, Full Groom, or Nail Trim.
_Avoid_: Treatment, package, product

**Offering**:
One individually identified, bookable combination of **Service**, **Applicable Size**, **Duration**, and price, which a **Dog Owner** picks when booking. It never changes in place; it is withdrawn and a replacement is added.
_Avoid_: Product, item, or **Service** (which is only one part of it)

**Price**:
The positive amount charged for an **Offering**.

**Applicable Size**:
The dogs an **Offering** is for: those of one **Dog Size**, or dogs of any size.
_Avoid_: Size applicability, size restriction, size range

**Duration**:
The length of time an **Offering** reserves in the **Groomer**'s day, including preparation and cleanup for the next **Dog**.
_Avoid_: Length, slot length, grooming time

**Agreed Service**:
The **Service**, **Dog Size**, **Duration**, and price of the **Offering** chosen for an **Appointment**, fixed at the moment of booking.
_Avoid_: Booked service, snapshot, order line

**Dog Size**:
The studio's own weight-based category of a **Dog**: small, medium, or large.
_Avoid_: Breed, weight class

### People

**Dog Owner**:
The person who books an **Appointment** for their **Dog**. Their details are given with each **Appointment**; the studio keeps no separate file on them.
_Avoid_: Owner, customer, client, user

**Groomer**:
The single person who runs the studio and grooms every **Dog**.
_Avoid_: Owner, staff, employee

**Dog**:
The animal an **Appointment** is for, known only by its name and **Dog Size**.
_Avoid_: Pet, animal
