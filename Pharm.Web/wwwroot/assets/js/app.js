
$(document).ready(function(){
   $('.search-box form input').on('click',function(){
      $(this).parents('.search-box').addClass('show-result').find('.search-result').fadeIn();
   });
   $('.search-box form input').keyup(function(){
    $(this).parents('.search-box').addClass('show-result').find('.search-result').fadeIn();
    $(this).parents('.search-box').find('.search-result-list').fadeIn();
    if($(this).val().length == 0){
        $(this).parents('.search-box').removeClass('show-result').find('.search-result').fadeOut(100);
        $(this).parents('.search-box').find('.search-result-list').fadeIn();
    }else{
        $(this).parents('.search-box').find('.search-result').fadeIn(100);
        $(this).parents('.search-box').find('.search-result-list').fadeIn();  
    }
   });
   $(document).click(function(e){
    if($(e.target).is('.search-box *')) return;
    $('.search-result').hide();
   })
});


$(document).ready(function(){
    $('.category-list > ul > li:first-child').addClass('active');
    $('.category-list > ul > li').on('mouseenter',function(){
        $(this).addClass('active').siblings().removeClass('active');
    });
});

$(document).ready(function(){
    $(".do-nice-scroll").niceScroll({
        railalign:"left"
    });
});



var swiper = new Swiper('#homeSlider', {
    loop:true,
    autoplay:{
        delay:3000
    },

    effect:"fade",
  pagination: {
    el: '.swiper-pagination',
  },

  navigation: {
    nextEl: '.swiper-button-next',
    prevEl: '.swiper-button-prev',
  },

  
});

var swiper = new Swiper('#homeImportant', {
     spaceBetween:10,
     slidesPerView:"auto",
     freeMode:true,
     
  
    // Navigation arrows
    navigation: {
      nextEl: '.swiper-button-next',
      prevEl: '.swiper-button-prev',
    },
  });
  
var swiper = new Swiper('#homeAmazing', {
     spaceBetween:10,
     slidesPerView:"auto",
     freeMode:true,
     
  
    // Navigation arrows
    navigation: {
      nextEl: '.swiper-button-next',
      prevEl: '.swiper-button-prev',
    },
  });

  var swiper = new Swiper('#homeBestseller', {
     spaceBetween:10,
     slidesPerView:"auto",
     freeMode:true,
     
  
    // Navigation arrows
    navigation: {
      nextEl: '.swiper-button-next',
      prevEl: '.swiper-button-prev',
    },
  });



//var content = $('.js-product_seo-readmore');
//var btn = $('.js-product_btn-readmore');

//btn.on('click', function (e) {
//    e.preventDefault();
//    if (content.css('display') !== 'none') {
//        content.hide();
//        $(this).text('مشاهده بیشتر');
//    }
//    else {
//        content.show();
//        $(this).text('بستن');
//    }
//});
