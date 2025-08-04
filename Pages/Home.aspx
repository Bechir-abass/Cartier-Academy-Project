<%@ Page 
    Title="Home - Cartier Academy"
    MasterPageFile="~/MasterPages/Site.master"
    Language="C#"
    AutoEventWireup="true"
    CodeBehind="Home.aspx.cs"
    Inherits="CartierAcademy.WebForms.Pages.Home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
   
    <section class="hero-banner">
        <div class="hero-container">
            <div class="hero-content">
                <h1 class="hero-title">Your Bright Future Awaits</h1>
                <p class="hero-subtitle">Master cutting-edge IT skills through interactive multimedia courses taught by industry experts. Transform your career with hands-on learning experiences designed for the modern digital world.</p>
                <div class="hero-buttons">
                    <asp:HyperLink
                        runat="server"
                        CssClass="btn btn-primary btn-lg"
                        NavigateUrl="~/Pages/Courses.aspx">
                        🚀 Explore Courses
                    </asp:HyperLink>
                    <asp:HyperLink
                        runat="server"
                        CssClass="btn btn-secondary btn-lg"
                        NavigateUrl="~/Pages/Register.aspx">
                        ✨ Start Free Trial
                    </asp:HyperLink>
                </div>
            </div>
        </div>
    </section>

    
    <section class="features-section">
        <div class="main-container">
            <div class="section-header">
                <h2 class="section-title">Why Choose Cartier Academy?</h2>
                <p class="section-subtitle">Experience the future of IT education with our innovative learning platform</p>
            </div>
            <div class="features-grid">
                <div class="feature-card">
                    <div class="feature-icon">🧪</div>
                    <h3>Interactive Labs</h3>
                    <p>Get hands-on experience with real-world simulations and coding environments. Practice in safe, guided environments that mirror actual industry scenarios to solidify your understanding.</p>
                </div>
                <div class="feature-card">
                    <div class="feature-icon">👨‍🏫</div>
                    <h3>Expert Instructors</h3>
                    <p>Learn from seasoned industry professionals with years of practical experience and teaching excellence. Our instructors bring real-world insights directly to your learning journey.</p>
                </div>
                <div class="feature-card">
                    <div class="feature-icon">📊</div>
                    <h3>Track Progress</h3>
                    <p>Monitor your learning journey with detailed dashboards showing scores, achievements, and personalized next steps. Stay motivated with clear milestones and progress indicators.</p>
                </div>
            </div>
        </div>
    </section>



 
    <section class="featured-courses-section">
        <div class="main-container">
            <div class="section-header">
                <h2 class="section-title">Featured Courses</h2>
                <p class="section-subtitle">Discover our most popular courses designed to accelerate your career</p>
            </div>
            <div class="courses-grid">
                <asp:Repeater ID="rptFeaturedCourses" runat="server">
                    <ItemTemplate>
                        <article class="course-card">
                            <div class="course-header">
                                <div class="course-category"><%# Eval("Category") %></div>
                            </div>
                            <div class="course-body">
                                <div class="course-date">
                                    📅 Starts <%# Eval("StartDate", "{0:MMMM d, yyyy}") %>
                                </div>
                                <h4 class="course-title"><%# Eval("CourseName") %></h4>
                                <div class="course-meta">
                                    <span class="course-duration">⏱️ 8-12 weeks</span>
                                    <span class="course-level">📈 Beginner</span>
                                </div>
                                <div class="course-footer">
                                    <asp:HyperLink 
                                        runat="server" 
                                        CssClass="btn btn-outline-primary"
                                         NavigateUrl='<%# DataBinder.Eval(Container.DataItem, "CourseID", "~/Pages/CourseInfo.aspx?courseid={0}") %>'>
                                        View Details →
                                    </asp:HyperLink>
                                </div>
                            </div>
                        </article>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </section>


    <section class="testimonials-section">
        <div class="main-container">
            <div class="section-header">
                <h2 class="section-title">What Our Students Say</h2>
                <p class="section-subtitle">Real stories from students who transformed their careers</p>
            </div>
            <div class="testimonials-grid">
                <div class="testimonial-card">
                    <div class="testimonial-rating">
                        ⭐⭐⭐⭐⭐
                    </div>
                    <blockquote>
                        <p>"I went from zero coding knowledge to building my first ASP.NET site in just 8 weeks! The structured curriculum made complex concepts easy to understand. The interactive labs were game-changers."</p>
                        <footer>
                            <div class="testimonial-author">
                                <div class="author-avatar">H</div>
                                <div class="author-info">
                                    <strong>Hassan M.</strong>
                                    <span>Web Developer at TechCorp</span>
                                </div>
                            </div>
                        </footer>
                    </blockquote>
                </div>
                <div class="testimonial-card">
                    <div class="testimonial-rating">
                        ⭐⭐⭐⭐⭐
                    </div>
                    <blockquote>
                        <p>"The interactive quizzes and hands-on labs made all the difference in my learning journey. Best investment in my career! The support from instructors was incredible."</p>
                        <footer>
                            <div class="testimonial-author">
                                <div class="author-avatar">B</div>
                                <div class="author-info">
                                    <strong>Bechir Abbas</strong>
                                    <span>Software Engineer at InnovateTech</span>
                                </div>
                            </div>
                        </footer>
                    </blockquote>
                </div>
            </div>
        </div>
    </section>

   
    <asp:Panel ID="pnlCallToAction" runat="server">
        <section class="cta-section">
            <div class="main-container">
                <div class="cta-content">
                    <h2>Ready to Transform Your Career?</h2>
                    <p>Join thousands of learners who have successfully launched their IT careers with us. Start your journey today and unlock your potential in the digital world.</p>
                    <div class="cta-buttons">
                        <asp:HyperLink runat="server" CssClass="btn btn-primary btn-lg" NavigateUrl="~/Pages/Register.aspx">
                            🎯 Start Learning Free
                        </asp:HyperLink>
                        <asp:HyperLink runat="server" CssClass="btn btn-secondary btn-lg" NavigateUrl="~/Pages/ApplyInstructor.aspx">
                            🎓 Become an Instructor
                        </asp:HyperLink>
                    </div>
                </div>
            </div>
        </section>
    </asp:Panel>

   
    <section class="contact-section">
        <div class="main-container">
            <div class="contact-content">
                <h2>Have Questions?</h2>
                <p>Our dedicated support team is here to help you start your learning journey. Get personalized guidance and answers to all your questions.</p>
                <div class="contact-info">
                    <div class="contact-item">
                        <span class="contact-icon">📧</span>
                        <span>support@cartieracademy.com</span>
                    </div>
                    <div class="contact-item">
                        <span class="contact-icon">📞</span>
                        <span>+1 (555) 123-4567</span>
                    </div>
                    <div class="contact-item">
                        <span class="contact-icon">💬</span>
                        <span>24/7 Live Chat Support</span>
                    </div>
                </div>
                <asp:HyperLink 
                    runat="server" 
                    CssClass="btn btn-primary btn-lg"
                    NavigateUrl="~/Pages/ContactUs.aspx">
                    💌 Contact Us
                </asp:HyperLink>
            </div>
        </div>
    </section>

</asp:Content>