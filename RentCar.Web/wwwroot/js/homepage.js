// Homepage Search and Car Results Management
// This file handles the search form validation and AJAX car loading

$(document).ready(function() {
    // Initialize search form handler
    initSearchForm();
    
    // Optionally load available years for the filter dropdown
    // loadAvailableYears();
});

/**
 * Initialize the search form with validation and AJAX submission
 */
function initSearchForm() {
    const searchForm = $('#searchForm');
    const searchBtn = $('#searchBtn');
    
    searchForm.on('submit', function(e) {
        e.preventDefault();
        
        // Clear previous errors
        clearErrors();
        
        // Get form values
        const pickupDate = $('#pickupDate').val();
        const returnDate = $('#returnDate').val();
        const year = $('#yearFilter').val();
        
        // Client-side validation
        if (!validateSearchForm(pickupDate, returnDate)) {
            return false;
        }
        
        // Disable search button during request
        searchBtn.prop('disabled', true).text('Mencari...');
        
        // Make AJAX call to load available cars
        loadAvailableCars(pickupDate, returnDate, year);
    });
}

/**
 * Validate search form inputs
 * @param {string} pickupDate - Pickup date value
 * @param {string} returnDate - Return date value
 * @returns {boolean} - True if valid, false otherwise
 */
function validateSearchForm(pickupDate, returnDate) {
    let isValid = true;
    
    // Check if dates are filled
    if (!pickupDate) {
        showError('pickupDateError', 'Pickup date harus diisi');
        isValid = false;
    }
    
    if (!returnDate) {
        showError('returnDateError', 'Return date harus diisi');
        isValid = false;
    }
    
    // If both dates are provided, check if pickup <= return
    if (pickupDate && returnDate) {
        const pickup = new Date(pickupDate);
        const returnD = new Date(returnDate);
        const today = new Date();
        today.setHours(0, 0, 0, 0);
        
        if (pickup < today) {
            showError('pickupDateError', 'Pickup date tidak boleh di masa lalu');
            isValid = false;
        }
        
        if (pickup > returnD) {
            showError('returnDateError', 'Pickup date harus sebelum atau sama dengan return date');
            isValid = false;
        }
    }
    
    return isValid;
}

/**
 * Show error message for a specific field
 * @param {string} errorElementId - ID of the error span element
 * @param {string} message - Error message to display
 */
function showError(errorElementId, message) {
    $('#' + errorElementId).text(message).show();
}

/**
 * Clear all error messages
 */
function clearErrors() {
    $('.field-validation-error').text('').hide();
    $('#searchError').hide();
}

/**
 * Load available cars via AJAX
 * @param {string} pickupDate - Pickup date (YYYY-MM-DD format)
 * @param {string} returnDate - Return date (YYYY-MM-DD format)
 * @param {string} year - Optional year filter
 */
function loadAvailableCars(pickupDate, returnDate, year) {
    // TODO: Replace with actual API endpoint
    // Current placeholder: /api/cars/available
    const apiUrl = '/api/cars/available';
    
    // Build query parameters
    const params = {
        pickupDate: pickupDate,
        returnDate: returnDate
    };
    
    if (year && year !== '') {
        params.year = year;
    }
    
    // Make AJAX request
    $.ajax({
        url: apiUrl,
        method: 'GET',
        data: params,
        dataType: 'json',
        success: function(cars) {
            renderCarResults(cars);
            $('#searchBtn').prop('disabled', false).text('Cari');
        },
        error: function(xhr, status, error) {
            console.error('Error loading cars:', error);
            $('#searchError')
                .text('Terjadi kesalahan saat memuat data mobil. Silakan coba lagi.')
                .show();
            $('#searchBtn').prop('disabled', false).text('Cari');
            
            // Clear results on error
            $('#car-results').empty();
        }
    });
}

/**
 * Render car cards in the results container
 * @param {Array} cars - Array of car objects from API
 */
function renderCarResults(cars) {
    const resultsContainer = $('#car-results');
    resultsContainer.empty();
    
    if (!cars || cars.length === 0) {
        resultsContainer.html(
            '<div class="alert alert-error">Tidak ada mobil yang tersedia untuk periode yang dipilih.</div>'
        );
        return;
    }
    
    // Create car grid container
    const carGrid = $('<div>').addClass('cars-grid');
    
    // Render each car as a card
    cars.forEach(function(car) {
        const carCard = createCarCard(car);
        carGrid.append(carCard);
    });
    
    resultsContainer.append(carGrid);
}

/**
 * Create a car card HTML element
 * @param {Object} car - Car object with properties: carId, name, model, year, pricePerDay, imageUrl
 * @returns {jQuery} - jQuery element for the car card
 */
function createCarCard(car) {
    // Default image if not provided
    const imageUrl = car.imageUrl || car.ImageUrl || '/images/cars/default.jpg';
    const carName = car.name || car.Name || 'Unknown Car';
    const carYear = car.year || car.Year || '';
    const pricePerDay = car.pricePerDay || car.PricePerDay || 0;
    const carId = car.carId || car.CarId || '';
    
    // Format price with Indonesian number format
    const formattedPrice = new Intl.NumberFormat('id-ID').format(pricePerDay);
    
    // Build rental URL - placeholder route
    const rentalUrl = '/Rental/Create/' + carId;
    
    // Create card structure
    const card = $('<div>').addClass('car-card');
    
    // Car image
    const img = $('<img>')
        .attr('src', imageUrl)
        .attr('alt', carName)
        .addClass('car-image')
        .on('error', function() {
            $(this).attr('src', 'https://via.placeholder.com/300x200?text=No+Image');
        });
    
    // Car info section
    const carInfo = $('<div>').addClass('car-info');
    
    // Car name and year
    const carNameEl = $('<div>')
        .addClass('car-name')
        .text(carName + ' ' + carYear);
    
    // Price per day
    const carPrice = $('<div>')
        .addClass('car-price')
        .text('Harga: Rp. ' + formattedPrice + ' / hari');
    
    // Rent button
    const rentBtn = $('<a>')
        .attr('href', rentalUrl)
        .addClass('btn-rent')
        .text('Sewa Sekarang');
    
    // Assemble card
    carInfo.append(carNameEl, carPrice, rentBtn);
    card.append(img, carInfo);
    
    return card;
}

/**
 * Load available years for the filter dropdown (optional)
 * This can be called on page load to populate the year filter
 */
function loadAvailableYears() {
    // TODO: If you have an API endpoint for years, call it here
    // For now, you can hardcode years or leave it empty
    const years = [2025, 2024, 2023, 2022, 2021, 2020, 2019, 2018];
    const yearSelect = $('#yearFilter');
    
    years.forEach(function(year) {
        yearSelect.append($('<option>').attr('value', year).text(year));
    });
}

