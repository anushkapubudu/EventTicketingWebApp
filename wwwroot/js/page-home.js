// Events data will be loaded from API
let eventsData = [];

// DOM elements
const filterPills = document.querySelectorAll('.filter-pill');
const filterToggleBtn = document.getElementById('filterToggleBtn');
const filterChevron = document.getElementById('filterChevron');
const advancedFilters = document.querySelector('.advanced-filters-container');
const searchInput = document.getElementById('searchInput');
const eventsGrid = document.querySelector('.events-grid');
const upcomingEventsSection = document.querySelector('.upcoming-events');
const popularEventsSection = document.querySelector('.popular-events');

// State
let currentFilter = 'all';
let currentSearchTerm = '';

// Initialize the page
document.addEventListener('DOMContentLoaded', function() {
    loadEventsData();
    initializeFilters();
    initializeSearch();
    initializeAdvancedFilters();
    initializeClearButton();
});

// Load events data from API
async function loadEventsData() {
    // Check if server-side filters are active
    const hasServerFilters = document.querySelector('[data-has-filters]')?.dataset.hasFilters === 'true';
    
    if (hasServerFilters) {
        // If server-side filters are active, don't load from API
        // The server has already provided the filtered data
        console.log('Server-side filters active, skipping API load');
        return;
    }
    
    try {
        const response = await fetch('/api/events');
        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }
        eventsData = await response.json();
        console.log('Loaded events from API:', eventsData.length);
        
        // Display events after loading
        displayEvents(eventsData);
        displayUpcomingEvents();
        displayPopularEvents();
    } catch (error) {
        console.error('Error loading events:', error);
        // Show error message to user
        if (eventsGrid) {
            eventsGrid.innerHTML = '<p class="error-message">Failed to load events. Please refresh the page.</p>';
        }
    }
}

// Initialize filter pills
function initializeFilters() {
    filterPills.forEach(pill => {
        pill.addEventListener('click', function() {
            // Remove active class from all pills
            filterPills.forEach(p => p.classList.remove('active'));
            
            // Add active class to clicked pill
            this.classList.add('active');
            
            // Get filter value
            currentFilter = this.getAttribute('data-filter');
            
            // Apply filter
            applyFilters();
            });
        });
}

// Initialize search functionality
function initializeSearch() {
    // Search functionality is now handled by server-side form submission
    // No client-side search filtering needed
}

// Initialize advanced filters
function initializeAdvancedFilters() {
    if (filterToggleBtn) {
        filterToggleBtn.addEventListener('click', function() {
            if (advancedFilters) {
                advancedFilters.classList.toggle('show');
                if (filterChevron) {
                    filterChevron.classList.toggle('rotated');
                }
            }
        });
    }

    // Add event listeners to advanced filter checkboxes
    const venueCheckboxes = document.querySelectorAll('input[name="venue"]');
    const dateInputs = document.querySelectorAll('input[name="date"]');
    const priceCheckboxes = document.querySelectorAll('input[name="priceRange"]');

    venueCheckboxes.forEach(checkbox => {
        checkbox.addEventListener('change', applyFilters);
    });

    dateInputs.forEach(input => {
        input.addEventListener('change', applyFilters);
    });

    priceCheckboxes.forEach(checkbox => {
        checkbox.addEventListener('change', applyFilters);
    });
}

// Apply all filters
function applyFilters() {
    let filteredEvents = eventsData;
    
    // Apply category filter
    if (currentFilter !== 'all') {
        filteredEvents = filteredEvents.filter(event => 
            event.category.toLowerCase() === currentFilter.toLowerCase()
        );
    }

    // Apply search filter
    if (currentSearchTerm) {
        filteredEvents = filteredEvents.filter(event => 
            event.title.toLowerCase().includes(currentSearchTerm) ||
            event.description.toLowerCase().includes(currentSearchTerm) ||
            event.location.toLowerCase().includes(currentSearchTerm)
        );
    }

    // Apply advanced filters
    const selectedVenues = Array.from(document.querySelectorAll('input[name="venue"]:checked'))
        .map(cb => cb.value);
    
    const selectedDates = Array.from(document.querySelectorAll('input[name="date"]:checked'))
        .map(cb => cb.value);
    
    const selectedPrices = Array.from(document.querySelectorAll('input[name="priceRange"]:checked'))
        .map(cb => cb.value);

    if (selectedVenues.length > 0) {
        filteredEvents = filteredEvents.filter(event => 
            selectedVenues.some(venue => event.venue.toLowerCase().includes(venue.toLowerCase()))
        );
    }
    
    if (selectedDates.length > 0) {
        filteredEvents = filteredEvents.filter(event => {
            const eventDate = new Date(event.date);
            return selectedDates.some(dateFilter => {
            const today = new Date();
                        const tomorrow = new Date(today);
                        tomorrow.setDate(tomorrow.getDate() + 1);
                const nextWeek = new Date(today);
                nextWeek.setDate(nextWeek.getDate() + 7);
                const nextMonth = new Date(today);
                nextMonth.setMonth(nextMonth.getMonth() + 1);

                // Parse the date filter (it's a date string like "2024-12-25")
                const filterDate = new Date(dateFilter);
                
                if (filterDate.toDateString() === today.toDateString()) {
                    // Today: show events happening today
                    return eventDate.toDateString() === today.toDateString();
                } else if (filterDate.toDateString() === tomorrow.toDateString()) {
                    // Tomorrow: show events happening tomorrow
                        return eventDate.toDateString() === tomorrow.toDateString();
                } else if (filterDate.toDateString() === nextWeek.toDateString()) {
                    // This Week: show events happening within the next 7 days
                    return eventDate >= today && eventDate <= nextWeek;
                } else if (filterDate.toDateString() === nextMonth.toDateString()) {
                    // This Month: show events happening within the next 30 days
                    return eventDate >= today && eventDate <= nextMonth;
                } else {
                    // Exact date match for other cases
                    return eventDate.toDateString() === filterDate.toDateString();
                }
            });
        });
    }

    if (selectedPrices.length > 0) {
        filteredEvents = filteredEvents.filter(event => {
            return selectedPrices.some(priceRange => {
                switch (priceRange) {
                    case '0-1000':
                        return event.price >= 0 && event.price <= 1000;
                    case '1000-2000':
                        return event.price > 1000 && event.price <= 2000;
                    case '2000-5000':
                        return event.price > 2000 && event.price <= 5000;
                    case '5000+':
                        return event.price > 5000;
                    default:
                        return true;
                }
            });
        });
    }
    
    // Display filtered events
    displayEvents(filteredEvents);
}

// Display events in the grid
function displayEvents(events) {
    if (!eventsGrid) return;
    
    eventsGrid.innerHTML = ''; // Clear existing events
    
    if (events.length === 0) {
        eventsGrid.innerHTML = '<p class="no-events">No events found matching your criteria.</p>';
        return;
    }
    
    events.forEach(event => {
        const eventCard = createEventCard(event);
        eventsGrid.insertAdjacentHTML('beforeend', eventCard);
    });
}

// Create event card HTML
function createEventCard(event) {
    return `
        <div class="event-card">
        <img src="${event.image}" alt="${event.title}" class="event-image">
        <div class="event-content">
            <div class="event-category">${event.category.toUpperCase()}</div>
            <h3 class="event-title">${event.title}</h3>
            <div class="event-details">
                <span><i class="fas fa-calendar"></i> ${formatDate(event.date)}</span>
                    <span><i class="fas fa-map-marker-alt"></i> ${event.venue}</span>
            </div>
                <div class="event-price">LKR ${event.price}</div>
            <div class="event-actions">
                <a href="/Home/EventDetail/${event.id}" class="btn btn-outline view-details-btn">View Details</a>
                </div>
            </div>
        </div>
    `;
}

// Display upcoming events
function displayUpcomingEvents() {
    if (!upcomingEventsSection) return;
    
    const upcomingEvents = eventsData
        .filter(event => new Date(event.date) >= new Date())
        .sort((a, b) => new Date(a.date) - new Date(b.date))
        .slice(0, 6);

    const upcomingGrid = upcomingEventsSection.querySelector('.events-grid');
    if (upcomingGrid) {
        upcomingGrid.innerHTML = '';
        upcomingEvents.forEach(event => {
            const eventCard = createEventCard(event);
            upcomingGrid.insertAdjacentHTML('beforeend', eventCard);
        });
    }
}

// Display popular events
function displayPopularEvents() {
    if (!popularEventsSection) return;
    
    const popularEvents = eventsData
        .sort((a, b) => b.price - a.price) // Sort by price as popularity indicator
        .slice(0, 6);

    const popularGrid = popularEventsSection.querySelector('.events-grid');
    if (popularGrid) {
        popularGrid.innerHTML = '';
        popularEvents.forEach(event => {
            const eventCard = createEventCard(event);
            popularGrid.insertAdjacentHTML('beforeend', eventCard);
        });
    }
}

// Format date for display
function formatDate(dateString) {
    const date = new Date(dateString);
    return date.toLocaleDateString('en-US', {
        weekday: 'short', 
        month: 'short', 
        day: 'numeric',
        year: 'numeric'
    });
}

// Get filter label for display
function getFilterLabel(filterType, value) {
    const labels = {
        venue: {
            'stadium': 'Stadium',
            'theater': 'Theater',
            'concert-hall': 'Concert Hall',
            'outdoor': 'Outdoor'
        },
        date: {
            'today': 'Today',
            'tomorrow': 'Tomorrow',
            'week': 'This Week',
            'month': 'This Month'
        },
        price: {
            '0-1000': 'LKR 0 - LKR 1,000',
            '1000-2000': 'LKR 1,000 - LKR 2,000',
            '2000-5000': 'LKR 2,000 - LKR 5,000',
            '5000+': 'LKR 5,000+'
        }
    };
    return labels[filterType][value] || value;
}


// Clear all filters
function clearAllFilters() {
    // Reset category filter
    filterPills.forEach(pill => pill.classList.remove('active'));
    document.querySelector('.filter-pill[data-filter="all"]').classList.add('active');
    currentFilter = 'all';
    
    // Clear search
    if (searchInput) {
        searchInput.value = '';
        currentSearchTerm = '';
    }
    
    // Clear advanced filters
    document.querySelectorAll('input[type="checkbox"]').forEach(checkbox => {
        checkbox.checked = false;
    });
    
    // Hide advanced filters
    if (advancedFilters) {
        advancedFilters.classList.remove('show');
    }
    if (filterChevron) {
        filterChevron.classList.remove('rotated');
    }
    
    // Redirect to home page to clear server-side filters
    window.location.href = '/Home/Index';
}

// Add clear filters button functionality
document.addEventListener('DOMContentLoaded', function() {
    const clearFiltersBtn = document.getElementById('clearFilters');
    if (clearFiltersBtn) {
        clearFiltersBtn.addEventListener('click', clearAllFilters);
    }
});

// Initialize clear button functionality
function initializeClearButton() {
    const searchInput = document.getElementById('searchInput');
    const clearBtn = document.getElementById('clearSearchBtn');
    
    if (!searchInput || !clearBtn) return;
    
    // Show/hide clear button based on input value
    function toggleClearButton() {
        if (searchInput.value.trim() !== '') {
            clearBtn.style.display = 'flex';
        } else {
            clearBtn.style.display = 'none';
        }
    }
    
    // Show clear button if there's initial value
    toggleClearButton();
    
    // Listen for input changes
    searchInput.addEventListener('input', toggleClearButton);
    
    // Handle clear button click
    clearBtn.addEventListener('click', function() {
        searchInput.value = '';
        clearBtn.style.display = 'none';
        searchInput.focus();
        
        // If we're on a filtered page, redirect to home to clear all filters
        const currentUrl = new URL(window.location);
        if (currentUrl.searchParams.has('search') || 
            currentUrl.searchParams.has('venue') || 
            currentUrl.searchParams.has('date') || 
            currentUrl.searchParams.has('category') || 
            currentUrl.searchParams.has('priceRange')) {
            // Redirect to home page to clear all filters
            window.location.href = currentUrl.pathname;
        }
    });
}
