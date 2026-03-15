This is a Booking System for the travel industry. It allows users to:

- Search for holiday options (hotels and flights)
- Book a selected option
- Check the status of their booking

It consists of the following endpoints:

Search Endpoint

URL: /search  
Method: POST  
Description: Searches for available options. Depending on the request body, it can search for hotels or hotels and flights together.

Request Body (JSON)

json
{
  "destination": "SKP",
  "departureAirport": "STO",
  "fromDate": "2026-05-14T14:17:06.729Z",
  "toDate": "2026-06-14T14:17:06.729Z"
}

Example Response: 
{
  "options": [
    {
      "optionCode": "57132aa7-01ad-4b85-9b94-c74683712b90",
      "hotelCode": "8626",
      "flightCode": "U 415",
      "arrivalAirport": "SKP",
      "price": 61
    },
    {
      "optionCode": "45ef95db-b730-41f5-9493-755c308e38e7",
      "hotelCode": "8627",
      "flightCode": "U 415",
      "arrivalAirport": "SKP",
      "price": 73
    }
  ]
}

Booking Endpoint 
This endpoint requires authentication. You need to provide a valid X-Api-Key header with your request.
X-Api-Key: Pass12345

URL: /booking  
Method: POST  
Description: Books a selected option using its OptionCode.

Request Body (JSON)

json
{
    "optionCode": "f1d6a6a0-2bfc-4d2b-9b91-123456789abc"
}

Example Response:
{
  "bookingCode": "A1B2C3",
  "bookingTime": "2026-03-14T00:15:30Z"
}

CheckStatus Endpoint
URL: Booking/status?bookingCode=836e6c15-07cb-4fea-95fe-fd47ff3280dc
Method: Get  
Description: Gets the status of the booking. Needs to be supplied a booking code as a query parameter.

Example Response:
{
  "status": "Pending"
}