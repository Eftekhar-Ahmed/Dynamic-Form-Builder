$(document).ready(function () {

    let fieldIndex = 0;
    //Getall forms
    $.getJSON('/Home/GetForms', function (data) {
        var tbody = $("#formsTable tbody");
        tbody.empty();
        $.each(data.Table, function (i, form) {
            tbody.append(`
            <tr>
                <td>${form.FORMTITLE}</td>
                <td>
                   <button type="button" class="btn btn-primary showForm" data-id="${form.FORMID}">Preview</button>
                </td>
            </tr>
        `);
        });
    });

 //Preview Form
    $(document).on("click", ".showForm", function () {
        var formId = $(this).data("id");
        window.location.href = "/Form/Preview/" + formId;
    });


    // Add dropdown 
    $('#btnAddDropdown').click(function () {
        fieldIndex++;

        let fieldHtml = `
        <div class="field-box" data-index="${fieldIndex}">
            <div class="field-top">
                <label><input type="checkbox" name="fieldRequired"> Required</label>
            </div>
            <div class="field-content">
                <span class="level-label">Level ${fieldIndex}</span>
                <input type="hidden" name="fieldLabel" value="Level ${fieldIndex}" />
                <div id="countryDropdown_${fieldIndex}"></div>
            </div>
        </div>`;

        $('#dropdownContainer').append(fieldHtml);

        //dianamic deopdown
        $.get('/Form/GetCountryDropdown', function (html) {
            $(`#countryDropdown_${fieldIndex}`).html(html);
        });
    });

    // Clear form
    $('#btnClearForm').click(function () {
        $('#formTitle').val("");
        $('#dropdownContainer').empty();
        fieldIndex = 0;
    });

    // Submit form
    $('#formBuilder').submit(function (e) {
        e.preventDefault();

        let formTitle = $('#formTitle').val().trim();
        if (!formTitle) {
            alert("Form Title is required!");
            return;
        }

        let fields = [];
        $('#dropdownContainer .field-box').each(function () {
            fields.push({
                Label: $(this).find('input[name="fieldLabel"]').val(),
                Required: $(this).find('input[name="fieldRequired"]').is(':checked'),
                Option: $(this).find('select[name="country"]').val()
            });
        });

        let data = { FormTitle: formTitle, Fields: fields };

        $.ajax({
            url: '/Form/saveForm',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(data),
            success: function (response) {
                if (!response || !response.fields) {
                    alert("Error: Invalid response from server");
                    return;
                }

                $('#formsTable tbody').append(`
                    <tr>
                        <td>${response.formtitle}</td>
                        <td>
                            <button type="button" class="btn btn-primary showForm" data-id="${response.formid}">Show</button>
                        </td>
                    </tr>
                `);

                $('#formTitle').val('');
                $('#dropdownContainer').empty();
                fieldIndex = 0;
            },
            error: function (xhr) {
                alert('Error saving form: ' + xhr.responseText);
            }
        });
    });
});
